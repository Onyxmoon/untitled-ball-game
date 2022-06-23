using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class FireProjectile : ActionNode
{
    public GameObject projectile;
    public Vector3 projectileSpawnPosition;
    public int maxProjectiles;
    public float firingDelay;
    private SpooferHiveController _spooferHiveController;
    
    protected override void OnExecute()
    {
        if (!_spooferHiveController)
        {
            _spooferHiveController = gameObject.GetComponent<SpooferHiveController>();
            SetupHiveProjectiles();
        }
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        _spooferHiveController.TryToFireProjectile();
        return State.Succeeded;
    }
    private void SetupHiveProjectiles()
    {
        _spooferHiveController.SetProjectileSpawnPosition(projectileSpawnPosition);
        _spooferHiveController.SetProjectile(projectile);
        _spooferHiveController.SetMaxProjectiles(maxProjectiles);
        _spooferHiveController.SetFiringDelay(firingDelay);
        _spooferHiveController.InstantiateProjectiles();
    }
}