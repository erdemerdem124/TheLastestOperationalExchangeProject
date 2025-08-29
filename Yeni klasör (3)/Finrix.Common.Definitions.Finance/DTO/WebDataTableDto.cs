using System;
using System.Collections.Generic;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO
{
    public class WebDataTableDto : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }

        public string? TableId { get; set; }

        public List<WebHeaderRow> HeaderRows { get; set; }
        public List<WebDataRow> DataRows { get; set; }
        public DateTime DateAdded { get; set; }

        public WebDataTableDto()
        {
            HeaderRows = new List<WebHeaderRow>();
            DataRows = new List<WebDataRow>();
        }

        public int? GetHash()
        {
            throw new NotImplementedException();
        }
    }
    public class WebHeaderRow : List<WebDataTableCell>
    {

    }

    public class WebDataRow : List<WebDataTableCell>
    {
        public WebDataRow()
        {

        }
        public WebDataRow(string ClassName)
        {
            this.Class = ClassName;
        }
        public WebDataRow(string identifier, string data)
        {
            this.Identifier = identifier;
            this.HiddenData = data;
        }
        public string Identifier { get; set; }
        public string HiddenData { get; set; }
        public string Class { get; set; }

    }
    public class WebDataTableCell
    {
        public WebDataTableCell()
        {
            Class = "";
            InnerHtml = "";
        }
        public WebDataTableCell(string Value)
        {
            Class = "";
            InnerHtml = Value;
        }
        public WebDataTableCell(string Value, string ClassName)
        {
            Class = ClassName;
            InnerHtml = Value;
        }
        public WebDataTableCell(string Value, string ClassName, bool IsEditable)
        {
            this.IsEditable = IsEditable;
            Class = ClassName;
            InnerHtml = Value;
        }
        public WebDataTableCell(string Value, bool IsEditable)
        {
            this.IsEditable = IsEditable;
            Class = "";
            InnerHtml = Value;
        }
        public bool IsEditable { get; set; } = false;
        public string Class { get; set; }
        public string InnerHtml { get; set; }
        public int ColSpan { get; set; } = 1;
    }

    public class HtmlGenericControl
    {
        public string tag;

        public Dictionary<string, string> Attributes;

        public string InnerHtml { get; set; }
        public List<HtmlGenericControl> Controls { get; set; } = new List<HtmlGenericControl> { };
        public string InnerText { get; set; }

        public HtmlGenericControl(string tag)
        {
            this.tag = tag;
            this.Attributes = new Dictionary<string, string>();
        }


    }

}

