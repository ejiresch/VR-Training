
using development_a;
using System.Collections;
using UnityEngine;

/// <summary>
/// Diese Task ist für das Trennen einer bestehenden Verbindung
/// zwischen einem ConnectorObject und einem Connectible-Objekt zuständig.
///
/// Die Task wartet, bis das verbundene Objekt gegriffen und
/// dadurch erfolgreich vom Connector getrennt wurde.
/// </summary>
public class DisconnectCompresse: Task
{
    public GameObject connector;
    public GameObject connectible;

    /// <summary>
    /// Initialisiert die DisconnectTask und sucht
    /// die benötigten Objekte.
    /// </summary>
    public override void StartTask()
    {
        base.StartTask();

        connector = base.FindTool(connector.name);
        connectible = base.FindTool(connectible.name);

        if (connector == null || connectible == null)
        {
            Debug.LogError("DisconnectTask: Connector oder Connectible nicht gefunden!");
            return;
        }

        // Prüfen, ob die benötigten Komponenten vorhanden sind.
        if (connector.GetComponent<ConnectorObject>() == null ||
            connectible.GetComponent<Connectible>() == null)
        {
            Debug.LogError("DisconnectTask: Benötigte Komponenten fehlen!");
            return;
        }
    }

    /// <summary>
    /// Setzt den Abschlussstatus des Connectors zurück,
    /// damit die Task erneut ausgeführt werden kann.
    /// </summary>
    protected override void CompReset()
    {
        if (connector != null)
        {
            connector.GetComponent<ConnectorObject>()
                .SetTaskFinished(false);
        }
    }

    /// <summary>
    /// Wartet, bis die Verbindung erfolgreich getrennt wurde.
    /// Anschließend wird die Task beendet.
    /// </summary>
    protected override IEnumerator TaskRunActive()
    {
        while (!connector.GetComponent<ConnectorObject>()
                 .GetTaskCompletion())
        {
            if (!connectible.GetComponent<Connectible>().GetIsGrabbed())
            {
                connectible.GetComponent<Connectible>().OnDrop();
            }

            // Wartet, bis der Connector den Abschluss der Verbindung meldet.

            // Wartet bis zum nächsten FixedUpdate-Zyklus.
            yield return new WaitForFixedUpdate();
        }

        // Spielt den Sound "Plop" ab, sobald die Verbindung abgeschlossen ist.
        FindObjectOfType<SoundManager>()
            .ManageSound("Plop", true, 1f);

        // Beendet die aktuelle Task.
        EndTask();

        // Prüft, ob die Jump-Taste gedrückt wurde.
        if (Input.GetButtonDown("Jump"))
        {
            // Setzt den Connector auf abgeschlossen.
            connector.GetComponent<ConnectorObject>()
                .SetTaskFinished(true);
        }
    }
}
