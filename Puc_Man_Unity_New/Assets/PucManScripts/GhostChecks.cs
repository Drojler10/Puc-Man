using UnityEngine;

public class GhostChecks : MonoBehaviour
{
    [Header("ChlamydiaChecks")]
    [SerializeField] public bool GoAwayChlamydia;
    [SerializeField] float CheckAreaChlamydia;
    [SerializeField] Transform ChlamydiaCheckTransform;
    [SerializeField] LayerMask ChlamydiaLayer;

    [Header("Unky")]
    [SerializeField] public bool FindANewWayUnky;
    [SerializeField] float CheckAreaUnky;
    [SerializeField] Transform UnkyCheckTransform;
    [SerializeField] LayerMask UnkyLayer;

    private void Update()
    {
        GoAwayChlamydia = Physics2D.OverlapCircle(ChlamydiaCheckTransform.position, CheckAreaChlamydia, ChlamydiaLayer);
        FindANewWayUnky = Physics2D.OverlapCircle(UnkyCheckTransform.position, CheckAreaUnky, UnkyLayer);
    }
}
