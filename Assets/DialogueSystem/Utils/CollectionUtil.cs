using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace DS.Utils
{
    public static class CollectionUtil
    {
        public static void AddItem<Ky,Val>(this SerializableDictionary<Ky, List<Val>> serializableDict, Ky key, Val value)
        {
            if (serializableDict.ContainsKey(key))
            {
                serializableDict[key].Add(value);
                return;
            }
            serializableDict.Add(key, new List<Val>() {value});
        }

    }
}
