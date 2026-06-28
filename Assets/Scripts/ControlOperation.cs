using System.Collections;
using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class ControlOperation : MonoBehaviour
{
    private InputManager input;

    private static Stack<Operation> operations = new Stack<Operation>();

    private void Awake()
    {
        input = InputManager.Instance;
    }

    private void Update()
    {
        if (input.GetKey(InputManager.InputKey.SplitSelect) && input.GetKeyDown(InputManager.InputKey.UndoOperation))
        {
            Debug.Log("Undo operation!");
            RemoveOperation();
        }
    }

    public static void AddOperation(Operation _operation)
    {
        operations.Push(_operation);
    }

    public static void RemoveOperation()
    {
        if (operations.Peek() != null)
        {
            Operation op = operations.Pop();
            op.t.position = new Vector2(op.x, op.y);
        }
    }

    public class Operation
    {
        public Operation(Transform _t, float _x, float _y)
        {
            t = _t;
            x = _x;
            y = _y;
        }

        public Transform t;
        public float x;
        public float y;
    }
}
