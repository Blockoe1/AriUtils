using UnityEngine;

[System.Serializable]
public class TestInterfaceClass : ITestInterface
{
    [SerializeField] private float param;
    [SerializeField] private float param2;

    public void TestFunction()
    {
        Debug.Log("Worked for TestClass");
    }
}
