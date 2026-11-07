using UnityEngine;

public class BaseGrenade : BaseBulletScript
{
    public bool explodeOnContact;
    public float damageRadius = 50f;
    public float explosionForce = 500f;

    protected virtual void Start()
    {
    }

    protected override void Update()
    {
    }
    protected virtual void Explode()
    {
        DamageInRadius();
        PhotonView pv = GetComponent<PhotonView>();
        if (pv != null && pv.instantiationId >= 1)
        {
            if (pv.isMine)
            {
                PhotonNetwork.Destroy(gameObject);
            }
        }
        else
        {
            OnRecycle();
        }
    }

    protected virtual void DamageInRadius()
    {
        if (damage < 0f || (parentView != null && !parentView.isMine))
        {
            return;
        }

        Vector3 explosionPos = base.transform.position;
        Collider[] array = Physics.OverlapSphere(explosionPos, damageRadius);

        for (int i = 0; i < array.Length; i++)
        {
            Rigidbody rb = array[i].GetComponentInParent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, explosionPos, damageRadius, 1f, ForceMode.Impulse);
            }
            IDamageReciver damageReciver = array[i].GetComponentInParent<IDamageReciver>();
            if (damageReciver != null)
            {
                int viewId = (parentView != null) ? parentView.viewID : 0;
                damageReciver.Damage(damage, viewId);
            }
        }
    }

    public virtual void Throw(float strength, float torque)
    {
        GetComponent<Rigidbody>().linearVelocity = base.transform.forward * strength;
        GetComponent<Rigidbody>().AddTorque(new Vector3(0f, 0f, torque), ForceMode.Impulse);
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (explodeOnContact || collision.collider.CompareTag("Player"))
        {
            CancelInvoke("Explode");
            Explode();
        }
    }

    protected override void OnTriggerEnter(Collider collider)
    {
    }
}
