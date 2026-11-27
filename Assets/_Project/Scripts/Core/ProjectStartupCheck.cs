using UnityEngine;

public class ProjectStartupCheck : MonoBehaviour
{
    private void Start()
    {
        // Se emite un unico mensaje de advertencia al iniciar el proyectosa en la consola de Unity
        Debug.Log($"[Dkript2DAdventure] Comprobacion de inicio del proyecto: el componente responde activamente. Version de Unity: {Application.unityVersion}.", this);
    }
}
