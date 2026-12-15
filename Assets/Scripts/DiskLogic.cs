using UnityEngine;

public class DiskLogic : MonoBehaviour
{
    public GameObject vaseGranny;
    public GameObject vaseGrandpa;
    public bool vaseGrannyFilled;
    public bool vaseGrandpaFilled;
    public GameObject grannyPedestalSound;
    public float grannyPedestalHeight = 0.25f;
    public GameObject grandpaPedestalSound;
    public float grandpaPedestalHeight = 0.25f;
    public Transform disk;
    public float diskRotation = 90f;
    public GameObject diskMovementSound;
    public Transform grannyPedestal;
    public Transform grandpaPedestal;
    public float pedestalMoveSpeed = 1.5f;
    public float diskRotateSpeed = 30f;
    public bool grannyVaseFinished;
    public bool grandpaVaseFinished;
    public GameObject vasePlaceCollider1;
    public GameObject vasePlaceCollider2;

    private Vector3 _grannyTargetPos;
    private Vector3 _grandpaTargetPos;
    private Quaternion _diskTargetRot;
    private bool _diskMoving;

    private void Start()
    {
        if (grannyPedestal != null)
            _grannyTargetPos = grannyPedestal.position - Vector3.up * grannyPedestalHeight;
        if (grandpaPedestal != null)
            _grandpaTargetPos = grandpaPedestal.position - Vector3.up * grandpaPedestalHeight;
        if (disk != null)
            _diskTargetRot = disk.rotation * Quaternion.Euler(0f, diskRotation, 0f);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;

        if (vaseGrannyFilled && !grannyVaseFinished && grannyPedestal != null)
        {
            if (grannyPedestalSound != null && !grannyPedestalSound.activeSelf) grannyPedestalSound.SetActive(true);
            grannyPedestal.position = Vector3.MoveTowards(grannyPedestal.position, _grannyTargetPos, Time.deltaTime * pedestalMoveSpeed);
            if (Vector3.Distance(grannyPedestal.position, _grannyTargetPos) < 0.01f)
                grannyVaseFinished = true;
        }

        if (vaseGrandpaFilled && !grandpaVaseFinished && grandpaPedestal != null)
        {
            if (grandpaPedestalSound != null && !grandpaPedestalSound.activeSelf) grandpaPedestalSound.SetActive(true);
            grandpaPedestal.position = Vector3.MoveTowards(grandpaPedestal.position, _grandpaTargetPos, Time.deltaTime * pedestalMoveSpeed);
            if (Vector3.Distance(grandpaPedestal.position, _grandpaTargetPos) < 0.01f)
                grandpaVaseFinished = true;
        }

        if (grannyVaseFinished && grandpaVaseFinished && disk != null && !_diskMoving)
        {
            _diskMoving = true;
            if (diskMovementSound != null) diskMovementSound.SetActive(true);
        }

        if (_diskMoving && disk != null)
        {
            disk.rotation = Quaternion.RotateTowards(disk.rotation, _diskTargetRot, Time.deltaTime * diskRotateSpeed);
        }
    }
}
