
using development_a;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class manages a task for disconnecting an existing compressor connection.
///
/// At the beginning, the Connector and the corresponding Connectible object
/// are initialized. The connection status is then monitored.
/// Once the disconnection process has been completed, a sound is played
/// and the task is terminated.
///
/// This class inherits from the base class Task.
/// </summary>
public class DisconnectCompresse : Task
{
    /// <summary>
    /// The ConnectorObject used to disconnect the existing connection.
    /// </summary>
    public GameObject connector;

    /// <summary>
    /// The Connectible object from which the connector should be disconnected.
    /// </summary>
    public GameObject connectible;

    /// <summary>
    /// Initializes the disconnection task.
    ///
    /// First, the StartTask method of the base class is called.
    /// Afterwards, the Connector and Connectible objects are searched
    /// for by their names in the available tool collection.
    ///
    /// If both objects are found, the connector is activated
    /// and assigned to the Connectible object.
    /// </summary>
    public override void StartTask()
    {
        // Initializes the parent Task class.
        base.StartTask();

        // Searches for the connector in the available tool collection.
        connector = base.FindTool(connector.name);

        // Searches for the object from which the connection should be disconnected.
        connectible = base.FindTool(connectible.name);

        // Checks whether both required objects have been found.
        if (connector != null && connectible != null)
        {
            // Activates the connector for the disconnection process.
            connector.GetComponent<ConnectorObject>().connectorActive = true;

            // Assigns the connector to the Connectible object.
            connectible.GetComponent<Connectible>()
                .SetConnector(connector.GetComponent<ConnectorObject>());
        }
    }

    /// <summary>
    /// Resets the completion status of the connector.
    ///
    /// This ensures that the task can be executed again.
    /// </summary>
    protected override void CompReset()
    {
        // Resets the connector's completion status.
        connector.GetComponent<ConnectorObject>().SetTaskFinished(false);
    }

    /// <summary>
    /// Monitors the progress of the disconnection process.
    ///
    /// The coroutine waits for the ConnectorObject to report
    /// that the process has been completed.
    /// Once the operation is finished, a sound is played
    /// and the current task is terminated.
    /// </summary>
    /// <returns>
    /// A coroutine that monitors the disconnection process.
    /// </returns>
    protected override IEnumerator TaskRunActive()
    {
        // Waits until the connector reports that the operation is completed.
        while (!connector.GetComponent<ConnectorObject>()
                       .GetTaskCompletion())
        {
            // Waits until the next FixedUpdate cycle.
            yield return new WaitForFixedUpdate();
        }

        // Plays the "Plop" sound after successful disconnection.
        FindObjectOfType<SoundManager>()
            .ManageSound("Plop", true, 1f);

        // Ends the current task.
        EndTask();

        // Checks whether the Jump key has been pressed.
        if (Input.GetButtonDown("Jump"))
        {
            // Sets the connector's completion status to true.
            connector.GetComponent<ConnectorObject>()
                .SetTaskFinished(true);
        }
    }
}
