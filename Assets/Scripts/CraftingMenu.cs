using Assets.Globals;
using UnityEngine;
using UnityEngine.InputSystem;

public class CraftingMenu : MonoBehaviour
{
    [SerializeField] private GameObject CMenu;
    [SerializeField] private GameObject Inventory;
    [SerializeField] private GameObject Book;
    [SerializeField] private GameObject Page1;
    [SerializeField] private GameObject Page2;
    [SerializeField] private GameObject Page3;
    [SerializeField] private GameObject Page4;
    [SerializeField] private GameObject Page5;
    [SerializeField] private GameObject Page6;
    [SerializeField] private GameObject Page7;
    [SerializeField] private GameObject Page8;
    [SerializeField] private GameObject Combiner;
    [SerializeField] private GameObject FinalProduct;

    [SerializeField] private GameObject BookLeftArrow;
    [SerializeField] private GameObject BookRightArrow;
    [SerializeField] private GameObject InvLeftArrow;
    [SerializeField] private GameObject InvRightArrow;

    private PlayerController player;
    private int screenWidth;
    private int screenHeight;

    public bool showCraftingMenu;



    void ScreenInit()
    {
        screenWidth = Screen.width;
        screenHeight = Screen.height;
   
    }

    void InitializeVars()
    {
        showCraftingMenu = false;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    
    void Start()
    {
        ScreenInit();
        InitializeVars();
        player = GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleInputs();

        if (!showCraftingMenu )
        {
            CMenu.gameObject.SetActive(false);
            
        }
        else if ( showCraftingMenu )
        {
            CMenu.gameObject.SetActive(true);
        }
        
    }

    void HandleInputs()
    {
        if (Keyboard.current.rKey.isPressed)
        {
            ScreenInit();
        }
        if (Keyboard.current.cKey.wasReleasedThisFrame)
        {
            showCraftingMenu = !showCraftingMenu;
            
        }
        if (Keyboard.current.periodKey.wasReleasedThisFrame) 
        {
            
        }
    }

    void PageLeft()
    {

    }
}
