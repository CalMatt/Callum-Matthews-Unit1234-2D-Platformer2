using UnityEngine;
using UnityEngine.UI;

public class selection2 : MonoBehaviour
{
    //Skip this section and go to string exercise(int input)
    int userInput;
    Button button;
    Slider slider;
    Text output;

    void Start()
    {
        button = GameObject.Find("btn_exercise2").GetComponent<Button>();
        slider = GameObject.Find("input_exercise2").GetComponent<Slider>();
        output = GameObject.Find("out_exercise2").GetComponent<Text>();
        //button.onClick.AddListener(OnExerciseButtonClicked);
    }

    // 
    public void OnExerciseButtonClicked()
    {
        int sliderValue = Mathf.RoundToInt(slider.value);
        output.text = exercise(sliderValue);
    }

    //write a program that takes a number from the user and determines whether it's odd or even
    string exercise(int input)
    {
        //Write your program here





        return "exercise 2";
    }
}
