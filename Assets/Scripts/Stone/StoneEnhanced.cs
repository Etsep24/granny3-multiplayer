using UnityEngine;

public class StoneEnhanced : MonoBehaviour
{
    public MeshFilter mf;
    public Mesh stoneLava;
    public Mesh stoneIcy;
    public Mesh stoneMagenta;
    public Texture stoneLavaTexture;
    public Texture stoneIcyTexture;
    public Texture stoneMagentaTexture;
    public GameObject impactLava;
    public GameObject impactIce;
    public GameObject impactPower;
    public GameObject impactSmoke;
    public GameObject impactSmokeNoHits;
    public bool onCollision;
    public bool grannyShot;
    [HideInInspector]
    public bool isProjectile;

    private int _slingVariant;
    private bool _hasImpacted;
    private float _spawnTime;

    private void Start()
    {
        _spawnTime = Time.time;
        string activeSkin = PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default");
        _slingVariant = activeSkin == "Ice" ? 1 : (activeSkin == "Lava" ? 2 : (activeSkin == "Magenta" ? 3 : 0));
        if (mf == null) mf = GetComponent<MeshFilter>();
        var rend = GetComponent<Renderer>();

        if (_slingVariant == 1 && stoneIcy != null)
        {
            if (mf != null) mf.sharedMesh = stoneIcy;
            if (rend != null && stoneIcyTexture != null) rend.material.mainTexture = stoneIcyTexture;
        }
        else if (_slingVariant == 2 && stoneLava != null)
        {
            if (mf != null) mf.sharedMesh = stoneLava;
            if (rend != null && stoneLavaTexture != null) rend.material.mainTexture = stoneLavaTexture;
        }
        else if (_slingVariant == 3 && stoneMagenta != null)
        {
            if (mf != null) mf.sharedMesh = stoneMagenta;
            if (rend != null && stoneMagentaTexture != null) rend.material.mainTexture = stoneMagentaTexture;
        }
    }

    private bool IsCombatProjectile()
    {
        return isProjectile || (onCollision && gameObject.layer != 7);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!IsCombatProjectile() || !onCollision || _hasImpacted || Time.time - _spawnTime < 0.05f) return;
        if (other.collider != null && ShouldIgnoreCollider(other.collider)) return;
        SpawnImpact(other.contacts.Length > 0 ? other.contacts[0].point : transform.position, other.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsCombatProjectile() || onCollision || _hasImpacted || Time.time - _spawnTime < 0.05f) return;
        if (other == null || ShouldIgnoreCollider(other)) return;
        if (other.isTrigger &&
            other.GetComponentInParent<AI_Granny>() == null &&
            other.GetComponentInParent<AI_Grandpa>() == null)
            return;
        SpawnImpact(transform.position, other);
    }

    private bool ShouldIgnoreCollider(Collider hitCol)
    {
        if (grannyShot && hitCol.GetComponentInParent<AI_Granny>() != null) return true;
        if (!grannyShot && hitCol.CompareTag("Player")) return true;
        return false;
    }

    private void SpawnImpact(Vector3 point, Collider hitCol)
    {
        _hasImpacted = true;
        GameObject fx = impactSmokeNoHits;
        int deathType = 0;

        if (_slingVariant == 1) { fx = impactIce; deathType = 1; }
        else if (_slingVariant == 2) { fx = impactLava; deathType = 2; }
        else if (_slingVariant == 3) { fx = impactPower; deathType = 0; }
        else if (impactSmoke != null) { fx = impactSmoke; }

        if (fx != null) Instantiate(fx, point, Quaternion.identity);

        if (!grannyShot && hitCol != null)
        {
            var ec = Object.FindFirstObjectByType<EnemyController>();
            if (hitCol.GetComponentInParent<AI_Granny>() != null)
                ec?.GrannyDeathS(deathType, true);
            else if (hitCol.GetComponentInParent<AI_Grandpa>() != null)
                ec?.GrandpaDeathS(deathType, true);
            else if (hitCol.GetComponentInParent<CrowChimney>() is CrowChimney crow)
                crow.HurtBird();
            else if (hitCol.GetComponentInParent<AI_Alligator>() is AI_Alligator alli)
                alli.HurtAlligatorWeapon();
        }
    }
}
