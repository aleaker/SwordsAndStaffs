using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int resources;

    private void Awake()
    {
        Instance = this;
    }
    //void Start()
    //{
    //    PlayerController.Instance.OnResourcePickUp += PlayerController_OnResourcePickUp;
    //}

    //// Update is called once per frame
    //void Update()
    //{
        
    //}

    //private void PlayerController_OnResourcePickUp(object sender, PlayerController.OnResourcePickUpArgs e)
    //{
    //    AddResources(e.resourceAmount);
    //}

    //public void AddResources(int ResourceAmount)
    //{
    //    resources += ResourceAmount;
    //    Debug.Log(resources);
    //}

    public int GetResources()
    {
        return resources;
    }
}
