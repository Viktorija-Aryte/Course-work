using System;
using System.Text;
using UnityEngine;
using Random = UnityEngine.Random;

public class LSystemGenerator : MonoBehaviour
{
    //set of rules we will be using
    public Rule[] rules;

    public string aksiom;

    [Range(0, 15)]
    public int iterationLimit = 1;

    [SerializeField]
    private bool ignoreRandomBranch = false;

    [SerializeField]
    [Range(0, 1)]
    private double probabilityToIgnore = 0.5f;
    public void Start()
    {
        // Debug.Log(GenerateTheSentence(aksiom));
    }

    //generate the sentence
    /*
     * @Param
     * word - a word from which a new sentence will be generated
     */
    public string GenerateTheSentence(string word = null)
    {
        if (word == null)
        {
            //if no word given start with the aksiom
            word = aksiom;
        }
        
        //start the recurssive growth
        return Grow(word);
    }

    private string Grow(string word, int currentIteration = 0)
    {
        //if current iteration reached iteration limit
        if (currentIteration >= iterationLimit)
        {
            return word;
        }
        //tools to make a new word
        StringBuilder updatedWord = new StringBuilder();
        
        //transfer all of the char from original word to a new one
        //call a recussive rule processing
        for(int i = 0; i < word.Length; i++)
        {
            char temp = word[i];
            updatedWord.Append(temp);
            /*
             * @param
             * updateWord - workable word at the moment
             * temp - current simbol being processed
             * currentIteration - the current iteration num
             */
            UseRulesRecursivelly(updatedWord, temp, currentIteration);
        }
        
        //return the processed string from a stringBuilder
        return updatedWord.ToString();
    }

    private void UseRulesRecursivelly(StringBuilder newWord, char letter, int currentIteration)
    {
        //for every rule in the process the string
        for (int i = 0; i < rules.Length; i++)
        {
            var rule = rules[i];
            //if a letter in the word consides with the letter of the rule
            //use the rule
            if (rule.variable == letter.ToString())
            {
                if (ignoreRandomBranch && currentIteration > 1)
                {
                    if (Random.value < probabilityToIgnore)
                    {
                        return;
                    }
                }
                //AB -> A(AB)B
                newWord.Append(Grow(rule.Get_word(), currentIteration + 1));
            }
        }
    }
}
