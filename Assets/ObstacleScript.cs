using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ObstacleScript : MonoBehaviour
{
    public GameObject parentObstacle;
    public Collider[] obstaclePoints;
    public List<GameObject> obstaclePool = new List<GameObject>();
    public bool unlockedJump;
    public bool unlockedCrouch;
    public GameObject jumpObjects;
    public GameObject crouchObjects;
    private List<GameObject> currentObstacles = new List<GameObject>();
    private Dictionary<GameObject, GameObject> obstacleDictionary = new Dictionary<GameObject, GameObject>();
    public DrivingTester drivingTester;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        obstaclePoints = parentObstacle.GetComponentsInChildren<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) { newObstacles(10); }
    }

    public void newObstacles(int howMany)
    {
        if (!unlockedJump) { if (drivingTester.currentlevel >= 2) { unlockedJump = true; } }
        if (!unlockedCrouch) { if (drivingTester.currentlevel >= 3) { unlockedCrouch = true; } }

        if (unlockedCrouch && !obstaclePool.Contains(crouchObjects)) { obstaclePool.Add(crouchObjects); }
        if (unlockedJump && !obstaclePool.Contains(jumpObjects)) { obstaclePool.Add(jumpObjects); }
        int usedMany = 0;
        if (howMany <  obstaclePoints.Length) { usedMany = howMany; } else { usedMany = obstaclePoints.Length; }

        for (int i = 0; i < usedMany; i++)
        {
            
            GameObject ChosenParent = obstaclePoints[Random.Range(0, obstaclePoints.Length)].gameObject;
            if (Vector3.Distance(drivingTester.rb.position, ChosenParent.transform.position) > 60)
            {
                //Deleting Old
                if (obstacleDictionary.ContainsKey(ChosenParent))
                {
                    GameObject deltingObject = obstacleDictionary[ChosenParent];
                    obstacleDictionary.Remove(ChosenParent);
                    Destroy(deltingObject);
                }

                //New
                GameObject obstacle = Instantiate(obstaclePool[Random.Range(0, obstaclePool.Count)], ChosenParent.transform.position, ChosenParent.transform.rotation, ChosenParent.transform);
                currentObstacles.Add(obstacle);
                obstacleDictionary.Add(ChosenParent, obstacle);
            }
        }
    }
}
