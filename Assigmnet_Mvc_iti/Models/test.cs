namespace Assigmnet_Mvc_iti.Models
{
    interface ISort
    {
        void Sort(int[] arr);
    }
    public class BobbleSort : ISort
    {
        public void Sort(int[] arr)
        { }
    }
    public class SelectionSort : ISort
    {
        public void Sort(int[] arr)
        {

        }
    }
    class Stack
    {
        int[] arr;
        ISort sortObj;
        public Stack(ISort _sortObj)
        {
            //SortObj = new BobbleSort();
            sortObj = _sortObj;
        }
        public void SortStack()//(ISort _sort)
        {
            sortObj.Sort(arr);
        }
    }
}
