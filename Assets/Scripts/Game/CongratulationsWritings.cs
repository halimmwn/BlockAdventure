using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CongratulationsWritings : MonoBehaviour
{
    public List<GameObject> writings;
    // Start is called before the first frame update
    void Start()
    {
      GameEvents.ShowCongratulationsWritings += ShowCongratulationsWritings;
    }

    private void OnDisable()
    {
      GameEvents.ShowCongratulationsWritings -= ShowCongratulationsWritings;
    }
    private void ShowCongratulationsWritings()
    {
       var index = UnityEngine.Random.Range(0, writings.Count);
       writings[index].SetActive(true);
    }


}
