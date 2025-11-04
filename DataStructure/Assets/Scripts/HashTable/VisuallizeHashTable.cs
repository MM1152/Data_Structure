using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class VisuallizeHashTable : MonoBehaviour
{
    [Header("Hash Prefabs")]
    public HashNode prefabs;
    public Transform prefabsRootTransform;

    [Header("UI")]
    public TMP_Dropdown hashFunctionDropDown;
    public TMP_Dropdown hashMethodDropDown;

    public TMP_InputField input_Key;
    public TMP_InputField input_Value;

    public Button addButton;
    public Button removeButton;
    public Button clearButton;

    private ChainingHashTable<int, int> chainingHash;
    private List<HashNode> hashNodeList = new List<HashNode>();

    private IDictionary<int, int> currentHashTable;

    private void Start()
    {
        chainingHash = new ChainingHashTable<int, int>();
        currentHashTable = chainingHash;
         
        DrawHashTable(currentHashTable.Count);

        addButton.onClick.AddListener(() =>
        {
            currentHashTable.Add(int.Parse(input_Key.text), int.Parse(input_Value.text));
            UpdateHashTable(int.Parse(input_Key.text));
        });
        removeButton.onClick.AddListener(() =>
        {
            currentHashTable.Remove(int.Parse(input_Key.text));
            UpdateHashTable(int.Parse(input_Key.text));
        });
        clearButton.onClick.AddListener(() =>
        {
            currentHashTable.Clear();
            UpdateHashTable();
        });
        hashFunctionDropDown.onValueChanged.AddListener((index) =>
        {
            ClearHashTable();
            if(index == 0)
            {
                currentHashTable = new ChainingHashTable<int, int>();
                DrawHashTable(currentHashTable.Count);
                hashMethodDropDown.options.Clear();
                hashMethodDropDown.onValueChanged.RemoveListener(ChangeDropDownValue);
            }
            else
            {
                hashMethodDropDown.options.Clear();
                TMP_Dropdown.OptionData option = new TMP_Dropdown.OptionData();
                option.text = "Linear";
                TMP_Dropdown.OptionData option1 = new TMP_Dropdown.OptionData();
                option1.text = "Quadratic";
                TMP_Dropdown.OptionData option2 = new TMP_Dropdown.OptionData();
                option2.text = "DoubleHash";

                hashMethodDropDown.options.Add( option);
                hashMethodDropDown.options.Add( option1);
                hashMethodDropDown.options.Add( option2);
                hashMethodDropDown.onValueChanged.AddListener(ChangeDropDownValue);
                currentHashTable = new OpenAdressingHashTable<int, int>();
                DrawHashTable(currentHashTable.Count);
            }
        });
    }

    private void ClearHashTable()
    {
        for (int i = 0; i < hashNodeList.Count; i++)
        {
            Destroy(hashNodeList[i].gameObject);
        }
        hashNodeList.Clear();
    }

    private void DrawHashTable(int size)
    {
        int count = 0;
        for(int i = hashNodeList.Count; i < size; i++)
        {
            HashNode node = Instantiate(prefabs, prefabsRootTransform);
            hashNodeList.Add(node);
            node.UpdateText($"l : {count++}");
        }
    }

    private void UpdateHashTable(int key = 0)
    {
        if(currentHashTable is ChainingHashTable<int, int>)
        {
            var chaged = currentHashTable as ChainingHashTable<int, int>;
            for (int i = 0; i < hashNodeList.Count; i++)
            {
                var list = chaged.FindIndex(i);
                string msg = $"l : {i} ";
                hashNodeList[i].UpdateText(msg);
                if (list == null) continue;

                foreach (var data in list)
                {
                    msg += $"K : {data.Key} V : {data.Value} ";
                }
                hashNodeList[i].UpdateText(msg);
            }
        }
        if (currentHashTable is OpenAdressingHashTable<int, int>)
        {
            var chaged = currentHashTable as OpenAdressingHashTable<int, int>;
            int index = chaged.FindIndex(key);
            hashNodeList[index].UpdateText($"l : {index} K : {key} V : {currentHashTable[key]}");
        }

    }
    
    private void ChangeDropDownValue(int index)
    {
        if(index == 0)
        {
            ((OpenAdressingHashTable<int, int>)currentHashTable).ProbingStrategy = ProbingStrategy.Linear;
        }
        if (index == 1)
        {
            ((OpenAdressingHashTable<int, int>)currentHashTable).ProbingStrategy = ProbingStrategy.Quadratic;
        }
        if (index == 2)
        {
            ((OpenAdressingHashTable<int, int>)currentHashTable).ProbingStrategy = ProbingStrategy.DoubleHash;
        }
    }
}
