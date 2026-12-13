using UnityEngine;

public class CommandInvoker : MonoBehaviour
{
    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
    }
}