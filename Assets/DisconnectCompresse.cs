
using development_a;
using System.Collections;
using UnityEngine;

/// <summary>
/// This class manages a task for disconnecting an existing compressor connection.
///
/// The user disconnects the Connectible object by grabbing it
/// and pulling it away from the ConnectorObject.
///
/// Once the disconnection has been completed, a sound is played
/// and the task is terminated.
///
/// This class inherits from the base class Task.
/// </summary>
public class DisconnectCompresse : Task
{
    /// <summary>
    /// The ConnectorObject from which the connection should be disconnected.
    /// </summary>
    public GameObject connector;

    /// <summary>
    /// The Connectible object that the user needs to disconnect.
    /// </summary>
    public GameObject connectible;

    /// <summary>
    /// Initializes the disconnection task.
    ///
    /// The Connector and Connectible objects are searched for
    /// in the available tool collection and assigned to each other.
    /// </summary>
    public override void StartTask()
    {
        // Initializes the parent Task class.
        base.StartTask();

        // Searches for the connector in the available tool collection.
        connector = base.FindTool(connector.name);

        // Searches for the Connectible object.
        connectible = base.FindTool(connectible.name);

        // Checks whether both objects were found.
        if (connector != null && connectible != null)
        {
            // Assigns the connector to the Connectible object.
            connectible.GetComponent<Connectible>()
                .SetConnector(connector.GetComponent<ConnectorObject>());
        }
        else
        {
            Debug.LogError("Connector or Connectible could not be found!");
        }
    }

    /// <summary>
    /// Resets the completion status of the connector.
    ///
    /// This allows the task to be executed again.
    /// </summary>
    protected override void CompReset()
    {
        // Resets the connector's completion status.
        connector.GetComponent<ConnectorObject>()
            .SetTaskFinished(false);
    }

    /// <summary>
    /// Monitors the disconnection process.
    ///
    /// Waits until the user grabs the Connectible object
    /// and successfully disconnects it from the ConnectorObject.
    /// Once the disconnection is completed, a sound is played
    /// and the task is terminated.
    /// </summary>
    /// <returns>
    /// A coroutine that monitors the disconnection process.
    /// </returns>
    protected override IEnumerator TaskRunActive()
    {
        // Waits until the connector reports that the object was disconnected.
        while (!connector.GetComponent<ConnectorObject>()
                         .GetTaskCompletion())
        {
            yield return new WaitForFixedUpdate();
        }

        // Plays the completion sound.
        FindObjectOfType<SoundManager>()
            .ManageSound("Plop", true, 1f);

        // Ends the current task.
        EndTask();
    }
}
