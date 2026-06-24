using System;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] ParkingTrigger[] parkingTrigger;
    [SerializeField] ParkingArrow parkingArrow;
    [SerializeField] ArcadeCar[] car;
    [SerializeField] int currentIndex = 0;

    [SerializeField] CarCamera carCamera;

    [SerializeField] EndGame endGame;
    [SerializeField] Timer timer;

    [SerializeField] StartMenu startMenu;
    bool gameStarted = false;
    void Awake()
    {
        gameStarted = false;
        currentIndex = 0;
        startMenu.MainMenu();
        timer.StopTimer();


        foreach (ParkingTrigger trigger in parkingTrigger)
            trigger.OnParked += HandleCarParked;
        

        // carCamera.target = car[currentIndex].transform;
        // parkingTrigger[currentIndex].gameObject.SetActive(true);
        // parkingArrow.target = parkingTrigger[currentIndex].transform;
        // parkingArrow.position = car[currentIndex].transform;
        foreach (ArcadeCar c in car)
            c.enabled = false;

        foreach (ParkingTrigger trigger in parkingTrigger)
            trigger.gameObject.SetActive(false);

        parkingArrow.gameObject.SetActive(false);

    }
     public void StartGame()
    {
        gameStarted = true;
        currentIndex = 0;
        timer.StartTimer();

        car[currentIndex].enabled = true;
        parkingTrigger[currentIndex].gameObject.SetActive(true);
        parkingArrow.gameObject.SetActive(true);

        carCamera.target = car[currentIndex].transform;

        parkingArrow.target = parkingTrigger[currentIndex].transform;
        parkingArrow.position = car[currentIndex].transform;

        timer.enabled = true;
    }

    void HandleCarParked(ArcadeCar parkedCar)
    {        
        Rigidbody rb = parkedCar.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
        car[currentIndex].enabled = false;
        parkingTrigger[currentIndex].gameObject.SetActive(false);

        currentIndex++;

        if (currentIndex < car.Length)
        {
            car[currentIndex].gameObject.SetActive(true);
            parkingTrigger[currentIndex].gameObject.SetActive(true);
            carCamera.target = car[currentIndex].transform;
            parkingArrow.target = parkingTrigger[currentIndex].transform;
            parkingArrow.position = car[currentIndex].transform;
        }
        else
        {
            gameStarted = false;
            timer.StopTimer();
            endGame.ShowEndGame(timer.ElapsedTime);
        }
    }

    void OnDestroy()
    {
        foreach (ParkingTrigger trigger in parkingTrigger)
            trigger.OnParked -= HandleCarParked;
    }
}