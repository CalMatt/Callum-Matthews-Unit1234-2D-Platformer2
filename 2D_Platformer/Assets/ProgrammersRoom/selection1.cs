using UnityEngine;
using UnityEngine.UI;

public class selection1 : MonoBehaviour
{
    //Skip this section and go to string exercise(int input)
    int userInput;
    Button button;
    Slider slider;
    Text output;

    void Start()
    {
        button = GameObject.Find("btn_exercise1").GetComponent<Button>();
        slider = GameObject.Find("input_exercise1").GetComponent<Slider>();
        output = GameObject.Find("out_exercise1").GetComponent<Text>();
        //button.onClick.AddListener(OnExerciseButtonClicked);
    }

    // 
    public void OnExerciseButtonClicked()
    {
        int sliderValue = Mathf.RoundToInt(slider.value);
        output.text = exercise(sliderValue);
    }

    //write a program that takes a students score (0-100) from input and returns grades:
    //90-100 > A
    //80-89 > B
    //70-79 > C
    //60-69 > D
    //Below 60 > F
    string exercise(int input)
    {
        string grade = "" ;
        //Write your program here
        if (input >= 90)
        {
            grade = "A";

        }
        else if (input >=80)
        {  
            grade = "B"; 
        }
        else if (input >=70)
        {
            grade = "C";
        }
        else if (input >=60)
        {
            grade = "D";
        }
        else if (input <60)
        {
            grade = "F";
        }
        return grade; 
    }
}
