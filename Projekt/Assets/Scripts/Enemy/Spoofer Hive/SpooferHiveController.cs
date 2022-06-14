using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpooferHiveController : MonoBehaviour
{
    private Vector3 _projectileSpawnPosition;
    private List<GameObject> _projectiles;
    private GameObject _projectile;
    private int _maxProjectileCount;
    private float _firingDelay;
    private float _firingCooldowntime;
    void OnDisable()
    {
        DeactivateAllProjectiles();
    }
    void Update()
    {
        _firingCooldowntime += Time.deltaTime;
    }
    public void InstantiateProjectiles()
    {
        _projectiles = new List<GameObject>();
        for(int i = 0; i < _maxProjectileCount; i++)
        {
            InstantiateProjectile();
        }
    }
    public void TryToFireProjectile()
    {
        bool noCooldown = _firingCooldowntime > _firingDelay;
        if(noCooldown)
        {
            FireProjectile();
            _firingCooldowntime = 0f;
        }
    }
    private void FireProjectile()
    {
        bool hasFired = false;
        for(int i = 0; i < _maxProjectileCount && !hasFired; i++)
        {
            bool isProjectileNotFired = _projectiles[i].activeSelf == false;
            if(isProjectileNotFired)
            {
                MoveProjectileToStartPosition(_projectiles[i]);
                _projectiles[i].SetActive(true);
                hasFired = true;
            }
        }
    }

    private void InstantiateProjectile()
    {
        _projectiles.Add(Instantiate(_projectile));
        _projectiles[_projectiles.Count-1].SetActive(false);
        MoveProjectileToStartPosition(_projectiles[_projectiles.Count-1]);
    }
    private void MoveProjectileToStartPosition(GameObject projectile)
    {
        projectile.transform.position = transform.position + transform.rotation*_projectileSpawnPosition;
        projectile.transform.rotation = transform.rotation;
    }
    private void DeactivateAllProjectiles()
    {
        foreach(GameObject projectile in _projectiles)
        {
            if(projectile != null)
            {
                projectile.SetActive(false);
            }
        }
    }
    public void SetMaxProjectiles(int count)
    {
        _maxProjectileCount = count;
    }
    public void SetProjectile(GameObject projectile)
    {
        _projectile = projectile;
    }
    public void SetProjectileSpawnPosition(Vector3 position)
    {
        _projectileSpawnPosition = position;
    }
    public void SetFiringDelay(float delay)
    {
        _firingDelay = delay;
    }

}
