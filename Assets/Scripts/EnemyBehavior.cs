using System.Collections.Generic;
using System.IO;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] float aggressionRange = 15.0f;
    EnemyController controller;
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();

        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Vector2Int> path = GetPath(ThirdPersonMovement.playerPosition);

        if (path.Count > 0)
        {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
            controller.SetMoveBuffer(path);
        }
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        //MoveNorth();

        // Maybe update your statemachine here? ;)
        if (controller.moveBuffer.Count == 0)
        {
            controller.SetMoveBuffer(GetPath(ThirdPersonMovement.playerPosition));
        }
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        List<Vector2Int> visited = new List<Vector2Int>();
        List<Vector2Int> cameFrom = new List<Vector2Int>();
        Queue<Vector2Int> unVisited = new Queue<Vector2Int>();

        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)

        Vector2Int start = controller.GetPosition(transform.position);

        visited.Add(start);
        unVisited.Enqueue(start);
        cameFrom.Add(start);


        Vector2Int goal = controller.GetPosition(aGoal);


        // you can check if a point is even walkable
        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal))
        {
            return path;
        }

        while (unVisited.Count > 0)
        {
            Vector2Int current = unVisited.Dequeue();
            if (current == goal) break;

            foreach (Vector2Int nextTile in controller.GetNeighbors(current))
            {
                if (visited.Contains(nextTile)) continue;
                unVisited.Enqueue(nextTile);
                visited.Add(nextTile);
                cameFrom.Add(current);
            }

        }

        if (visited.Contains(goal))
        {
            Vector2Int trace = goal;
            while (trace != start)
            {
                path.Add(trace);
                int index = visited.IndexOf(trace);
                trace = cameFrom[index];
            }
            path.Reverse();
        }
        return path;
    }
}
