using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using System.Collections;

public class GoalNavigatorAgent : Agent
{
    [Header("Object References")]
    public UIManager uiManager;
    public Transform goalTransform;

    [Header("Agent Movement")]
    public float moveForce = 10f;

    [Header("Episode Settings")]
    public Vector3 agentSpawnPosition = new Vector3(0, 0.5f, 0);
    public Vector3 goalSpawnPosition = new Vector3(5, 0.5f, 5);
    public float minDistanceToGoal = 1.0f;
    public float maxEpisodeTime = 30f;

    private Rigidbody rBody;
    private float episodeTimer = 0f;
    private float previousDistanceToGoal;
    private bool firstEpisodeStarted = false;

    public override void Initialize()
    {
        rBody = GetComponent<Rigidbody>();
        Time.timeScale = 1.0f;
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;

        // Delay first episode
        StartCoroutine(DelayedFirstEpisode());
    }

    private IEnumerator DelayedFirstEpisode()
    {
        Debug.Log("⏳ Waiting 15 seconds before first episode...");
        yield return new WaitForSeconds(15f);
        Debug.Log("✅ Starting first episode");
        firstEpisodeStarted = true;
        EndEpisode();  // Triggers OnEpisodeBegin
    }

    void FixedUpdate()
    {
        if (Time.timeScale != 1.0f)
        {
            Time.timeScale = 1.0f;
        }

        if (!firstEpisodeStarted) return;

        episodeTimer += Time.fixedDeltaTime;

        if (episodeTimer > maxEpisodeTime)
        {
            if (uiManager != null) uiManager.StopTimer();
            EndEpisode();
        }
    }

    public override void OnEpisodeBegin()
    {
        if (!firstEpisodeStarted) return;

        if (uiManager != null)
        {
            uiManager.IncrementAttempt();
            uiManager.StartTimer();
        }

        episodeTimer = 0f;
        rBody.linearVelocity = Vector3.zero;
        rBody.angularVelocity = Vector3.zero;

        transform.localPosition = agentSpawnPosition;
        goalTransform.localPosition = goalSpawnPosition;

        previousDistanceToGoal = Vector3.Distance(transform.localPosition, goalTransform.localPosition);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        if (!firstEpisodeStarted) return;

        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(goalTransform.localPosition);
        sensor.AddObservation(rBody.linearVelocity.x);
        sensor.AddObservation(rBody.linearVelocity.z);
    }

    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        if (!firstEpisodeStarted) return;

        float moveX = actionBuffers.ContinuousActions[0];
        float moveZ = actionBuffers.ContinuousActions[1];
        Vector3 movement = new Vector3(moveX, 0, moveZ);
        rBody.AddForce(movement * moveForce);

        float distanceToGoal = Vector3.Distance(transform.localPosition, goalTransform.localPosition);
        float distanceDelta = previousDistanceToGoal - distanceToGoal;
        AddReward(distanceDelta * 0.1f);
        previousDistanceToGoal = distanceToGoal;

        if (distanceToGoal < minDistanceToGoal)
        {
            SetReward(1f);
            if (uiManager != null) uiManager.StopTimer();
            EndEpisode();
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.ContinuousActions;
        actions[0] = Input.GetAxis("Horizontal");
        actions[1] = Input.GetAxis("Vertical");
    }

    void OnValidate()
    {
        if (this.isActiveAndEnabled)
        {
            if (Vector3.Distance(agentSpawnPosition, goalSpawnPosition) < minDistanceToGoal)
            {
                Debug.LogWarning("The Agent and Goal spawn positions are too close! This will cause an infinite loop.", this);
            }
        }
    }
}
