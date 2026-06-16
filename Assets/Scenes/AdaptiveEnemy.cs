using UnityEngine;
using UnityEngine.AI;

public class AdaptiveEnemy : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;
    private QLearning qLearning;

    private string currentState;
    private string currentAction;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        qLearning = GetComponent<QLearning>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        string oldState = currentState; 

        if (distance > 10f)
        {
            currentState = "PlayerFar";
        }
        else if (distance > 3f)
        {
            currentState = "PlayerNear";
        }
        else
        {
            currentState = "PlayerVeryNear";
        }


        currentAction = qLearning.ChooseAction(currentState);

        ExecuteAction(currentAction);

  
        float reward = EvaluateReward(currentState, currentAction);

     
        if (!string.IsNullOrEmpty(oldState))
        {
            qLearning.UpdateQValue(oldState, currentAction, reward, currentState);
        }
    }

    void ExecuteAction(string action)
    {
        switch (action)
        {
            case "Patrol":
                Patrol();
                break;
            case "Chase":
                Chase();
                break;
            case "Attack":
                Attack();
                break;
        }
    }

   
    float EvaluateReward(string state, string action)
    {
        if (state == "PlayerFar" && action == "Patrol") return 10f;
        if (state == "PlayerNear" && action == "Chase") return 10f;
        if (state == "PlayerVeryNear" && action == "Attack") return 12f;

      
        if (state == "PlayerVeryNear" && action == "Patrol") return -5f; 
        
        return -1f; 
    }

    void Patrol()
    {
        agent.isStopped = false;
    }

    void Chase()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    void Attack()
    {
        agent.isStopped = true;
        Debug.Log("Adaptive Attack! Memberikan aksi ofensif.");
    }
}