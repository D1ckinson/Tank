using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public class Pool<T>
        where T : Component
    {
        private readonly List<T> _items = new();
        private readonly Func<T> _createFunc;
        private readonly Func<T, bool> _itemActive;

        public Pool(Func<T> createFunc, int preCreatedCount = 10, Func<T, bool> itemActive = null)
        {
            _createFunc = createFunc ?? throw new ArgumentNullException();
            _itemActive = itemActive ??= item => item.gameObject.activeSelf;

            for (int i = 0; i < preCreatedCount; i++)
            {
                Create();
            }
        }

        public int ReleaseCount => _items.Count(_itemActive);

        public List<T> GetAllActive()
        {
            return _items.FindAll(item => item.gameObject.activeSelf);
        }

        public T Get(bool isActive = true)
        {
            T item = _items.FirstOrDefault(item => _itemActive(item) == false) ?? Create();
            item.gameObject.SetActive(isActive);

            return item;
        }

        public T Get(Transform position, bool isActive = true)
        {
            T item = _items.FirstOrDefault(item => item.gameObject.activeSelf == false) ?? Create();

            item.transform.position = position.position;
            item.gameObject.SetActive(isActive);

            return item;
        }

        public T Get(Vector3 position, bool isActive = true)
        {
            T item = _items.FirstOrDefault(item => item.gameObject.activeSelf == false) ?? Create();

            item.transform.position = position;
            item.gameObject.SetActive(isActive);

            return item;
        }

        public void DisableAll()
        {
            _items.ForEach(item => item.SetActive(false));
        }

        private T Create()
        {
            T item = _createFunc.Invoke();
            _items.Add(item);
            item.gameObject.SetActive(false);

            return item;
        }

        public void ForEach(Action<T> action)
        {
            _items.ForEach(action);
        }

        public void DestroyAll()
        {
            foreach (T item in _items)
            {
                if (item == null)
                {
                    continue;
                }

                UnityEngine.Object.Destroy(item.gameObject);
            }
        }
    }
}
