using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;

public class PlayerManaScript : MonoBehaviour
{
    public int manaCount { get; private set;}
    private int manaMax;
    // [SerializeField] private GameObject manaCounterGO;
    [SerializeField] private TMP_Text manaCounter;

    // Start is called before the first frame update
    void Start()
    {
        // manaCounter = manaCounterGO.GetComponent<TextMeshPro>();
        manaMax = 2;
        manaCount = manaMax;
        manaCounter.SetText("Mana: " + manaCount + "/" + manaMax);
    }

    // Update is called once per frame
    void Update()
    {
        if(manaCount>manaMax) manaCount = manaMax;
        manaCounter.SetText("Mana: " + manaCount + "/" + manaMax);
    }

    public void UseMana(int ammount)
    {
        manaCount -= ammount;
    }

    public void RecoverMana(int ammount)
    {
        manaCount += ammount;
    }

    public void AddMaxMana(int ammount)
    {
        int manaLeft = manaMax - manaCount;
        manaMax = ammount;
        manaCount = manaMax - manaLeft;
    }
    
}
