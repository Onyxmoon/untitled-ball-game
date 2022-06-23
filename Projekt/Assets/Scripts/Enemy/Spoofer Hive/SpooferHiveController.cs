using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
/// <summary>
/// @Author Markus Huth
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class SpooferHiveController : MonoBehaviour
{
    private Vector3 _projectileSpawnPosition;
    private List<GameObject> _projectiles;
    private GameObject _projectile;
    private Vector3 _pathPredictionAverage;
    private float _pathLength = 100f;
    private Collider _collider;
    private int _maxProjectileCount;
    private float _firingDelay;
    private float _firingCooldowntime;
    private UnityEvent<bool> _isPlayerInRange = new UnityEvent<bool>();
    void Start()
    {
        _collider = gameObject.GetComponent<Collider>();
    }
    void OnDisable()
    {
        DeactivateAllProjectiles();
    }
    void Update()
    {
        _firingCooldowntime += Time.deltaTime;
    }
    void FixedUpdate()
    {
        CalculatePredictionPathAverage();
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
        Collider projectileCollider = _projectiles[_projectiles.Count-1].GetComponent<Collider>();
        SpooferController spooferController = _projectiles[_projectiles.Count-1].GetComponent<SpooferController>();
        spooferController.SetHiveReference(gameObject);
        spooferController.SetIsPlayerInRangeListener(_isPlayerInRange);
        _projectiles[_projectiles.Count-1].SetActive(false);
        MoveProjectileToStartPosition(_projectiles[_projectiles.Count-1]);
        Physics.IgnoreCollision(_collider, projectileCollider);
    }
    private void MoveProjectileToStartPosition(GameObject projectile)
    {
        projectile.transform.position = transform.position + transform.rotation*_projectileSpawnPosition;
        projectile.transform.rotation = transform.rotation;
    }
    public void DeactivateAllProjectiles()
    {
        if(_projectiles != null)
        {
            foreach(GameObject projectile in _projectiles)
            {
                if(projectile != null)
                {
                    projectile.SetActive(false);
                }
            }
        }
    }
    private void CalculatePredictionPathAverage()
    {
        _pathPredictionAverage = Vector3.zero;
        List<Vector3> allPathPredictions = new List<Vector3>();
        if(_projectiles != null)
        {
            foreach(GameObject projectile in _projectiles)
            {
                if(projectile != null)
                {
                    allPathPredictions.Add(projectile.transform.rotation * (_pathLength * Vector3.forward) + projectile.transform.position);
                }
            }
            foreach(Vector3 path in allPathPredictions)
            {
                _pathPredictionAverage +=  path/allPathPredictions.Count;
            }
        }
    }
    public Vector3 GetPredictionPathAverage()
    {
        return _pathPredictionAverage;
    }
    public void SetPredictionPathLength(float length)
    {
        _pathLength = length;
    }
    public void SetIsPlayerInRange(bool isInRange)
    {
        _isPlayerInRange.Invoke(isInRange);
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
