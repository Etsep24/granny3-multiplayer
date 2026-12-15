using UnityEngine;

public class ShootLogicGranny : MonoBehaviour
{
    public Transform SPStone;
    public Transform SPStoneUnDirected;
    public GameObject StoneShoot;
    public float ForceSend = 24f;
    public GameObject Uncharged;
    public GameObject Charged;
    public AI_Granny AI;
    public Transform Player;
    public Animation Anim;
    public AudioSource SFXShoot;
    public AudioClip loadSling;

    private void Start()
    {
        if (Uncharged != null) Uncharged.SetActive(true);
        if (Charged != null) Charged.SetActive(false);
    }

    private void Update()
    {
    }

    public void LoadSFX()
    {
        if (SFXShoot != null && loadSling != null)
            SFXShoot.PlayOneShot(loadSling);
        if (Uncharged != null) Uncharged.SetActive(false);
        if (Charged != null) Charged.SetActive(true);
    }

    public void ShootStone(int directed)
    {
        if (Uncharged != null) Uncharged.SetActive(true);
        if (Charged != null) Charged.SetActive(false);

        if (SFXShoot != null) SFXShoot.Play();

        Transform sp = (directed != 0 && SPStone != null) ? SPStone : (SPStoneUnDirected != null ? SPStoneUnDirected : SPStone);
        if (sp == null || StoneShoot == null) return;

        GameObject proj = Instantiate(StoneShoot, sp.position, sp.rotation);
        if (proj.TryGetComponent<StoneEnhanced>(out var se))
        {
            se.isProjectile = true;
            se.grannyShot = true;
        }
        if (proj.TryGetComponent<StoneLogic>(out var sl))
        {
            sl.canHurtGeneral = false;
            sl.canHurtPlayer = true;
        }
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 dir = (directed != 0 && Player != null) ? (Player.position - sp.position).normalized : sp.forward;
            rb.AddForce(dir * ForceSend, ForceMode.Impulse);
        }
    }
}
