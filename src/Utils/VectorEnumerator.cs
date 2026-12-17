using System;
using System.Collections;
using System.Collections.Generic;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public interface IEnumerableVector<T, TVector> : IEnumerable<T>
        where T : unmanaged
        where TVector : unmanaged, IVectorN<T>
    {
        public new VectorEnumerator<T, TVector> GetEnumerator();
    }
    public struct VectorEnumerator<T, TVector> : IEnumerator<T>
        where T : unmanaged
        where TVector : unmanaged, IVectorN<T>
    {
        private readonly TVector _value;
        private int _index;
        [IN(LINE)] public VectorEnumerator(TVector value) { _value = value; _index = -1; }
        public T Current
        {
            [IN(LINE)]
            get
            {
                if ((uint)_index >= (uint)_value.Count) throw new InvalidOperationException();
                return _value[_index];
            }
        }
        object IEnumerator.Current { [IN(LINE)] get => Current; }
        [IN(LINE)] public void Dispose() { }
        [IN(LINE)] public bool MoveNext() => ++_index < _value.Count;
        [IN(LINE)] public void Reset() { _index = -1; }
    }
}
