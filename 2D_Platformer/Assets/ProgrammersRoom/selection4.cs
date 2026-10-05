using UnityEngine;
using UnityEngine.UI;

public class selection4 : MonoBehaviour
{
    //Skip this section and go to string exercise(int input)
    int userInput;
    Button button;
    InputField InputObject;
    Text output;

    void Start()
    {
        button = GameObject.Find("btn_exercise4").GetComponent<Button>();
        InputObject = GameObject.Find("input_exercise4").GetComponent<InputField>();
        output = GameObject.Find("out_exercise4").GetComponent<Text>();
        //button.onClick.AddListener(OnExerciseButtonClicked);
    }

    // 
    public void OnExerciseButtonClicked()
    {
        int userValue = 0;

        if (int.TryParse(InputObject.text, out int value))
        {
            userValue = value;
        }

        InputObject.text = userValue.ToString();

        output.text = exercise(userValue);
    }

    //Write a program that takes a number (1-7) as input and prints the
    //corresponding day of the week. For example, input 1 should output Monday,
    //2 should output Tuesday, and so on
    string exercise(int input)
    {
        //Write your program here
        return "exercise 4";
    }
}
