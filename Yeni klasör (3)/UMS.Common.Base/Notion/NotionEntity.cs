//namespace UMS.Common.Base.Notion
//{
//    using System;
//    using UMS.Common.Base.Abstract;

//    public abstract class NotionEntity : IEntity
//    {
//        public string NotionPageId { get; set; }
//        public DateTime DateAdded { get; set; }
//        public int Id { get; set; }
//        public int? _hash { get; set; }

//        public abstract int GetHash();
//    }

//    [AttributeUsage(AttributeTargets.Property)]
//    public class NotionPropertyAttribute : Attribute
//    {
//        public string Name { get; }

//        public NotionPropertyAttribute(string name)
//        {
//            Name = name;
//        }
//    }

//}
