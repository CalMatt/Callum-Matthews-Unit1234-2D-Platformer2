using UnityEngine;
using UnityEngine.UI;

public class selection3 : MonoBehaviour
{
    //Skip this section and go to string exercise(int input)
    int userInput;
    Button button;
    Slider slider;
    Text output;

    void Start()
    {
        button = GameObject.Find("btn_exercise3").GetComponent<Button>();
        slider = GameObject.Find("input_exercise3").GetComponent<Slider>();
        output = GameObject.Find("out_exercise3").GetComponent<Text>();
        //button.onClick.AddListener(OnExerciseButtonClicked);
    }

    // 
    public void OnExerciseButtonClicked()
    {
        int sliderValue = Mathf.RoundToInt(slider.value);
        output.text = exercise(sliderValue);
    }

    //Write a program that takes a number (1-7) as input and prints the corresponding
    //day of the week. For example, input 1 should output Monday, 2 should output Tuesday,
    //and so on.
    string exercise(int input)
    {
        //Write your program here
        return "exercise 3";
    }
}
