using System;
using System.Collections;
using UnityEngine;

public class FPSCamera : BaseCamera
{
    public static FPSCamera instance;

    public Transform CameraPosition;

    private bool allowUpdate;

    public LayerMask layerMask;

    private Camera cam;

    public bool isInSniperMode;

    private CharacterMotor ourPlayer;

    public static Action Enabled;

    public static Action Disabled;

    [Space]
    [Space]
    [Space]
    [Space]
    [SerializeField]
    private float normalFieldOfView = 65f;

    [SerializeField]
    private float sniperFieldOfView = 18f;

    [SerializeField]
    public float normalSmoothTime = 0.1f;

    [SerializeField]
    public float sniperSmoothTime = 0.1f;

    protected Vector2 initAngles;

    private float camInitAng = -1f;

    private Vector2 mouseDelta;

    private Vector2 mouseDeltaVel;

    private float offsY;

    private float yAng;

    private Vector3 spineAngles;

    private Vector3 moveOffset = Vector3.zero;

    private Vector3 bufMoveOffset = Vector3.zero;

    private Vector3 refVel;

    private Ray ray;

    private RaycastHit hitinfo;

    private bool hasTarget;

    private BodyPartDmgReceiver bodyPartDmgReceiver;

    private float aimDelay;

    // --- ÍÀÑÒÐÎÉÊÈ ÑÈÑÒÅÌÛ ÎÒÄÀ×È ---
    private float recoilX;
    private float recoilY;
    private float targetRecoilX;
    private float targetRecoilY;

    [Header("Recoil Smooth Settings")]
    [SerializeField] private float recoilSnappiness = 20f;
    [SerializeField] private float recoilReturnSpeed = 10f;

    private IEnumerator Start()
    {
        cam = Camera.main;
        instance = this;
        GameController.instance.cameraMode = CameraMode.FPS;
        yield return null;
        GameInputController.RotationStarted = (Action)Delegate.Combine(GameInputController.RotationStarted, new Action(OnRotationStarted));
        GameInputController.RotationFinished = (Action)Delegate.Combine(GameInputController.RotationFinished, new Action(OnRotationFinished));
        while (GameController.instance == null || GameController.instance.OurPlayer == null || GameController.instance.OurPlayer.playerWeaponManager == null)
        {
            yield return null;
        }
        GameController.MatchFinidhed += OnMatchFinidhed;
        GameController.ContinueMatch = (Action)Delegate.Combine(GameController.ContinueMatch, new Action(OnContinueMatch));
        ourPlayer = GameController.instance.OurPlayer;
        cam.transform.SetParent(ourPlayer.FPSCameraPosition);
        cam.transform.localPosition = Vector3.zero;
        cam.transform.localRotation = Quaternion.identity;

        if (GameWindow.instance != null)
        {
            GameWindow.instance.OnEnterFPSCameraMode();
        }

        cam.nearClipPlane = 0.17f;
        cam.fieldOfView = normalFieldOfView;
        yield return null;
        Enable();
        OnRotationStarted();
        PlayerWeaponManager playerWeaponManager = ourPlayer.playerWeaponManager;
        playerWeaponManager.WeaponSwitched = (Action)Delegate.Combine(playerWeaponManager.WeaponSwitched, new Action(OnWeaponSwitched));
    }

    private void OnMatchFinidhed()
    {
        if (base.enabled)
        {
            if (cam != null) cam.transform.SetParent(null);
            base.enabled = false;
            EnterSniperMode(false);
        }
    }

    private void OnContinueMatch()
    {
        if (CarOrPlayerSwitcher.instance.IsActiveCamera(this) && ourPlayer != null && cam != null)
        {
            base.enabled = true;
            cam.transform.SetParent(ourPlayer.FPSCameraPosition);
            cam.transform.localPosition = Vector3.zero;
            cam.transform.localRotation = Quaternion.identity;
        }
    }

    private void OnWeaponSwitched()
    {
        if (base.isActiveAndEnabled && ourPlayer != null && cam != null)
        {
            cam.transform.SetParent(ourPlayer.FPSCameraPosition);
            cam.transform.localPosition = Vector3.zero;
            cam.transform.localRotation = Quaternion.identity;
        }
    }

    private void OnRotationStarted()
    {
        if (camInitAng == -1f && ourPlayer != null)
        {
            initAngles.x = ourPlayer.characterAnimation.topBody.transform.parent.localEulerAngles.z;
            initAngles.y = ourPlayer.transform.eulerAngles.y;
            camInitAng = base.transform.parent.parent.localEulerAngles.x;
            allowUpdate = true;
        }
    }

    private void OnRotationFinished()
    {
    }

    public void OnEnable()
    {
    }

    private void OnDestroy()
    {
        GameController.MatchFinidhed -= OnMatchFinidhed;
        GameController.ContinueMatch = (Action)Delegate.Remove(GameController.ContinueMatch, new Action(OnContinueMatch));
        GameInputController.RotationStarted = (Action)Delegate.Remove(GameInputController.RotationStarted, new Action(OnRotationStarted));
        GameInputController.RotationFinished = (Action)Delegate.Remove(GameInputController.RotationFinished, new Action(OnRotationFinished));
        if (ourPlayer != null)
        {
            PlayerWeaponManager playerWeaponManager = ourPlayer.playerWeaponManager;
            playerWeaponManager.WeaponSwitched = (Action)Delegate.Remove(playerWeaponManager.WeaponSwitched, new Action(OnWeaponSwitched));
        }
    }

    private void LateUpdate()
    {
        if (allowUpdate && ourPlayer != null)
        {
            // Ïëàâíîå âîçâðàùåíèå ïðèöåëà ê öåíòðó ïîñëå îòäà÷è
            targetRecoilX = Mathf.Lerp(targetRecoilX, 0f, recoilReturnSpeed * Time.deltaTime);
            targetRecoilY = Mathf.Lerp(targetRecoilY, 0f, recoilReturnSpeed * Time.deltaTime);
            recoilX = Mathf.Lerp(recoilX, targetRecoilX, recoilSnappiness * Time.deltaTime);
            recoilY = Mathf.Lerp(recoilY, targetRecoilY, recoilSnappiness * Time.deltaTime);

            bufMoveOffset = moveOffset;
            moveOffset = Vector3.SmoothDamp(bufMoveOffset, GameInputController.instance.moveOffset, ref refVel, normalSmoothTime);

            // Ãîðèçîíòàëüíûé ïîâîðîò èãðîêà ìûøüþ + ñìåùåíèå îòäà÷è âáîê
            ourPlayer.transform.SetLocalEulerY(initAngles.y + moveOffset.x + recoilY);

            // Âåðòèêàëüíûé íàêëîí òåëà ìûøüþ + ñìåùåíèå îòäà÷è ââåðõ
            offsY = moveOffset.y + recoilX;
            ourPlayer.characterAnimation.topBody.SetLocalEulerX(0f - offsY);

            UpdateBulletPoint();
        }
    }

    // ÏÓÁËÈ×ÍÛÉ ÌÅÒÎÄ ÄËß ÌÀÒÅÌÀÒÈ×ÅÑÊÎÃÎ ÐÀÑ×ÅÒÀ ÎÒÄÀ×È
    public void AddRecoil(float pitch, float yaw)
    {
        targetRecoilX += pitch;
        targetRecoilY += UnityEngine.Random.Range(-yaw, yaw);
    }

    // ÏÐÈÅÌÍÈÊ ÄËß ÂÛÇÎÂÀ ÈÇ ÄÐÓÃÈÕ ÑÊÐÈÏÒÎÂ ×ÅÐÅÇ SENDMESSAGE
    private void AddRecoilFromMessage(float[] paramsArray)
    {
        if (paramsArray != null && paramsArray.Length >= 2)
        {
            AddRecoil(paramsArray[0], paramsArray[1]);
        }
    }

    public Vector3 GetCamLookBulletPoint()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return transform.position + transform.forward * 300f;

        ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out hitinfo, 300f, layerMask, QueryTriggerInteraction.Collide))
        {
            return hitinfo.point;
        }
        return ray.origin + ray.direction * 300f;
    }

    private void UpdateBulletPoint()
    {
        if (ourPlayer == null || ourPlayer.playerWeaponManager == null) return;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out hitinfo, 300f, layerMask, QueryTriggerInteraction.Collide))
        {
            ourPlayer.playerWeaponManager.bulletTargetPoint = hitinfo.point;
            return;
        }
        ourPlayer.playerWeaponManager.bulletTargetPoint = ray.origin + ray.direction * 60f;
    }

    public override void Enable()
    {
        base.Enable();
        if (cam != null && ourPlayer != null)
        {
            cam.transform.SetParent(ourPlayer.FPSCameraPosition);
            cam.transform.localPosition = Vector3.zero;
            cam.transform.localRotation = Quaternion.identity;
        }
        EnterSniperMode(false);
    }

    public override void Disable()
    {
        base.Disable();
        base.enabled = false;
        EnterSniperMode(false);
    }

    public override void EnterSniperMode()
    {
        isInSniperMode = !isInSniperMode;
        GameInputController.instance.EnterSniperMode(isInSniperMode);
        if (cam != null) cam.fieldOfView = ((!isInSniperMode) ? normalFieldOfView : sniperFieldOfView);
    }

    public void EnterSniperMode(bool val)
    {
        isInSniperMode = val;
        GameInputController.instance.EnterSniperMode(isInSniperMode);
        if (cam != null) cam.fieldOfView = ((!isInSniperMode) ? normalFieldOfView : sniperFieldOfView);
    }

    public void OnGoToMainMenu()
    {
        Disable();
        base.transform.SetParent(null);
    }
}