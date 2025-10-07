using UnityEngine;

[CreateAssetMenu(menuName = "ProcedularGeneration/L-System/Rule")]
public class Rule : ScriptableObject
{
    public string variable;
    //for example that the A will be changed to AB
    [SerializeField]
    private string[] rules = null;

    [SerializeField] private bool radomRules = false;

    //write down several rules so we can randomize what rules are used
    public string Get_word()
    {
        //if we enable random rules
        if (radomRules)
        {
            //TODO: make a random character generator
            //return a random rules from 
            int index = UnityEngine.Random.Range(0, rules.Length);
            return rules[index];
        }
        return rules[0];
    }

}
