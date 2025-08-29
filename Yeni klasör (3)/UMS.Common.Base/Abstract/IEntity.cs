using System;

namespace UMS.Common.Base.Abstract
{
    public interface IEntity
    {
        public abstract int Id { get; set; }
        //public abstract int? _hash { get; set; }

        public abstract DateTime DateAdded { get; set; }
        public abstract int? GetHash();

    }
}