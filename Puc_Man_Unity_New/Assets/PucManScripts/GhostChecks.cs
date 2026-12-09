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

    [Header("Punky")]
    [SerializeField] public bool RedirectPunky;
    [SerializeField] float CheckAreaPunky;
    [SerializeField] Transform PunkyCheckTransform;
    [SerializeField] LayerMask PunkyLayer;

    private void Update()
    {
        GoAwayChlamydia = Physics2D.OverlapCircle(ChlamydiaCheckTransform.position, CheckAreaChlamydia, ChlamydiaLayer);
        FindANewWayUnky = Physics2D.OverlapCircle(UnkyCheckTransform.position, CheckAreaUnky, UnkyLayer);
        RedirectPunky = Physics2D.OverlapCircle(PunkyCheckTransform.position, CheckAreaPunky, PunkyLayer);
    }
}
