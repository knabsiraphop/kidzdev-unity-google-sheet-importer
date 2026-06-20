using System;
using System.Collections.Generic;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor.Tests
{
    [Serializable]
    public class TestRow
    {
        public string key;
        public string displayName;
        public int value;
        public float multiplier;
        public bool isEnabled;
        public string[] tags;
        public int[] levels;
    }

    public class GoodTable : ScriptableObject
    {
        public List<TestRow> entries;
    }

    public class ArrayTable : ScriptableObject
    {
        public TestRow[] rows;
    }

    // A primitive collection declared before the real entries field — DeriveRowType must skip it.
    public class PrimitiveBeforeTable : ScriptableObject
    {
        public List<string> tags;
        public List<TestRow> entries;
    }

    public class NoCollectionTable : ScriptableObject
    {
        public int count;
        public TestRow single;
    }
}
