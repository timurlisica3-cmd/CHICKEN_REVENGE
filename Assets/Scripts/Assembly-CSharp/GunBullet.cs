using System.Collections;
using UnityEngine;

public class GunBullet : BaseBulletScript
{
    [SerializeField] private TrailRenderer tr;
    [SerializeField] protected bool makesHole = true;

    [Header("Heal Settings")]
    [SerializeField] private bool isHealingBullet = false;

    // Этот метод вызывается из BaseWeaponScript через SendMessage
    public void ActivateHealingMode()
    {
        isHealingBullet = true;
    }

    protected bool showHole;
    protected bool showBloodFX;
    protected IDamageReciver targetDamageReciver;
    [SerializeField] protected float recycleDelay = -1f;

    protected override void Update()
    {
        base.Update();
        CheckLifeTime();
    }

    public override void OnSpawn()
    {
        base.enabled = true;
        if (tr != null)
        {
            tr.Clear();
        }
    }

    public override void OnRecycle()
    {
        base.OnRecycle();
        targetDamageReciver = null;
    }

    private void OnEnable()
    {
    }

    public override void SetDamage(float val)
    {
        base.SetDamage(val);
        RaycastForTarget();
    }

    protected override void RaycastForTarget()
    {
        // Безопасный вызов отдачи без прямой ссылки на класс FPSCamera
        if (FPSCamera.instance != null)
        {
            // Создаем массив параметров: pitch (вверх) и yaw (в стороны)
            float[] recoilParams = new float[] { 2.5f, 1.2f };
            FPSCamera.instance.SendMessage("AddRecoilFromMessage", recoilParams, SendMessageOptions.DontRequireReceiver);
        }

        targetDamageReciver = null;
        showHole = true;
        showBloodFX = true;

        RaycastHit hitInfo;
        if (!Physics.Linecast(base.transform.position, base.transform.position + base.transform.forward * 250f, out hitInfo, targetLayers, QueryTriggerInteraction.Collide))
        {
            return;
        }

        if (hitInfo.collider.GetComponent<IDamageReciver>() != null)
        {
            showHole = false;
            if (hitInfo.collider.CompareTag("BodyPart"))
            {
                showBloodFX = !isHealingBullet;

                if (isOriginal)
                {
                    targetDamageReciver = hitInfo.collider.GetComponent<IDamageReciver>();
                    HUDManager.instance.ShowTextDamage(damage, hitInfo.point);
                }
            }
            else
            {
                targetDamageReciver = hitInfo.collider.GetComponent<IDamageReciver>();
            }
        }

        StartCoroutine(DamageTargetAndBoomIE((hitInfo.point - base.transform.position).magnitude / speed, hitInfo, showHole, showBloodFX));
    }

    private IEnumerator DamageTargetAndBoomIE(float t, RaycastHit hitInfo, bool showHo, bool showBloodF)
    {
        yield return new WaitForSeconds(t);

        if (isOriginal && targetDamageReciver != null)
        {
            bool isEnemy = false;
            float targetCurrentHP = 0f;

            PhotonView shooterPV = PhotonView.Find(parentViewID);
            CharacterMotor targetPlayer = hitInfo.collider.GetComponentInParent<CharacterMotor>();

            if (targetPlayer != null && targetPlayer.playerInfo != null)
            {
                // Считываем текущее здоровье цели
                targetCurrentHP = targetPlayer.playerInfo.hitPoints;
            }

            if (shooterPV != null)
            {
                CharacterMotor shooter = shooterPV.GetComponent<CharacterMotor>();
                if (shooter != null && targetPlayer != null && GameController.gameConfigData.gameMode == GameMode.TeamFight)
                {
                    if (targetPlayer.myTeam != shooter.myTeam)
                    {
                        isEnemy = true;
                    }
                }
            }

            if (isHealingBullet && !isEnemy)
            {
                // --- АВТОНОМНАЯ ЛОГИКА ЛЕЧЕНИЯ ДО 150 HP ---
                if (targetPlayer != null && targetCurrentHP < 150f)
                {
                    float finalHP = targetCurrentHP + damage;
                    if (finalHP > 150f)
                    {
                        finalHP = 150f;
                    }

                    // Записываем здоровье локально
                    targetPlayer.playerInfo.hitPoints = finalHP;

                    // Принудительно заставляем полоску здоровья обновиться на экране у локального игрока
                    if (targetPlayer.photonView.isMine && HipPointsWidget.instance != null)
                    {
                        HipPointsWidget.instance.UpdateHP(finalHP);
                    }

                    // Отправляем оригинальный RPC "UpdateHP" со стандартной структурой вашей игры
                    if (targetPlayer.photonView != null)
                    {
                        PhotonNetwork.RPC(targetPlayer.photonView, "UpdateHP", PhotonTargets.All, false, finalHP);
                    }
                }
            }
            else
            {
                // Наносим обычный урон противникам
                targetDamageReciver.Damage(damage, parentViewID);
            }
        }

        ShowBulletBoom(hitInfo, showHo, showBloodF);

        if (recycleDelay < 0f)
        {
            yield return null;
        }
        else
        {
            if (hitInfo.collider != null)
            {
                base.transform.SetParent(hitInfo.collider.transform);
            }
            base.enabled = false;
            base.transform.position = hitInfo.point;
            yield return new WaitForSeconds(recycleDelay);
        }
        base.gameObject.Recycle();
    }

    public virtual void ShowBulletBoom(RaycastHit hitInfo, bool showHole, bool showBlood)
    {
        bool isEnemyHit = false;
        if (isHealingBullet)
        {
            PhotonView shooterPV = PhotonView.Find(parentViewID);
            if (shooterPV != null)
            {
                CharacterMotor shooter = shooterPV.GetComponent<CharacterMotor>();
                CharacterMotor targetPlayer = hitInfo.collider.GetComponentInParent<CharacterMotor>();
                if (shooter != null && targetPlayer != null && GameController.gameConfigData.gameMode == GameMode.TeamFight)
                {
                    if (targetPlayer.myTeam != shooter.myTeam)
                        isEnemyHit = true;
                }
            }
        }

        if (isHealingBullet && !isEnemyHit)
        {
            return; // Для своих эффекты дыр и крови не спавним
        }

        if (showBlood)
        {
            WeaponsPoolManager.instance.ShowBloodParticles(hitInfo.point, hitInfo.normal);
        }
        else
        {
            WeaponsPoolManager.instance.ShowBulletHitFX(hitInfo.point, hitInfo.normal, type);
        }

        if (showHole && makesHole)
        {
            WeaponsPoolManager.instance.ShowBulletHole(hitInfo, showBlood);
        }
    }
}