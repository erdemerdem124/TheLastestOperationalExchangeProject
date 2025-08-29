//using Notion.Client;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection;
//using System.Threading;
//using System.Threading.Tasks;
//using UMS.Common.Base.Abstract;
//using UMS.Common.Base.Notion;

//namespace UMS.Common.Utilities.Notion
//{
//    public class NotionIntegrator
//    {
//        private readonly NotionClientWrapper _client;

//        public NotionIntegrator(string authToken, int maxRequests, TimeSpan timeSpan)
//        {
//            _client = new NotionClientWrapper(authToken, maxRequests, timeSpan);
//        }

//        public async Task<List<Database>> FetchAllDatabasesAsync()
//        {
//            return await _client.SearchDatabasesAsync();
//        }


//        // Fetches pages from a database based on provided parameters
//        public async Task<List<Page>> FetchPagesFromDatabaseAsync(string databaseId, DatabasesQueryParameters queryParams = null, int count = 999999)
//        {
//            if (queryParams is null)
//            {
//                queryParams = new DatabasesQueryParameters { };
//            }
//            if (queryParams.Filter is null)
//            {
//                queryParams.Filter = new CompoundFilter { Or = new List<Filter>() };
//            }

//            var pages = new List<Page>();
//            var startCursor = queryParams.StartCursor;

//            while (pages.Count < count)
//            {
//                queryParams.StartCursor = startCursor;
//                var response = await _client.QueryDatabaseAsync(databaseId, queryParams);
//                pages.AddRange(response.Results);

//                if (!response.HasMore || string.IsNullOrEmpty(response.NextCursor))
//                    break;

//                startCursor = response.NextCursor;
//                if (pages.Count + response.Results.Count > count)
//                {
//                    pages = pages.Take(count).ToList();
//                    break;
//                }
//            }

//            return pages;
//        }


//        // Edits a page in the database
//        public async Task<Page> UpdatePageAsync(string pageId, PagesUpdateParameters pageUpdateParams)
//        {
//            return await _client.UpdatePageAsync(pageId, pageUpdateParams);
//        }

//        // Inserts a new page into the database
//        public async Task<Page> CreatePageAsync(PagesCreateParameters newPageParams)
//        {
//            return await _client.CreatePageAsync(newPageParams);
//        }

//        public async Task<Database> CreateDatabaseAsync(DatabasesCreateParameters parameters)
//        {
//            return await _client.CreateDatabaseAsync(parameters);
//        }
//        public async Task<Page> RetrievePageAsync(string pageId)
//        {
//            return await _client.RetrievePageAsync(pageId);
//        }

//        //private Dictionary<string, Type> GetModelDefinitions()
//        //{
//        //    var modelDefinitions = new Dictionary<string, Type>();

//        //    // Get all DbSet properties from the current context
//        //    var dbSetProperties = NotionDbContext.GetType().GetProperties()
//        //                                .Where(p => p.PropertyType.IsGenericType &&
//        //                                            p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>));

//        //    // Add each DbSet property and its generic type to the dictionary
//        //    foreach (var property in dbSetProperties)
//        //    {
//        //        var modelType = property.PropertyType.GetGenericArguments().First();
//        //        modelDefinitions.Add(property.Name, modelType);
//        //    }

//        //    return modelDefinitions;
//        //}


//        public async Task AddEntityAsync(IEntity entity, CancellationToken cancellationToken = default)
//        {
//            throw new NotImplementedException();

//            //var properties = await GetNotionProperties(entity, cancellationToken);
//            //var newPage = new PagesCreateParameters
//            //{
//            //    Parent = new ParentPageInput { PageId = _rootPageId },
//            //    Properties = properties
//            //};
//            //var createdPage = await this.CreatePageAsync(newPage);
//            //entity.NotionPageId = createdPage.Id;
//        }

//        public async Task UpdateEntityAsync(IEntity entity, CancellationToken cancellationToken = default)
//        {
//            var pageId = entity.NotionPageId;
//            var properties = await GetNotionProperties(entity, cancellationToken);
//            var updatePage = new PagesUpdateParameters
//            {
//                Properties = properties
//            };
//            await this.UpdatePageAsync(pageId, updatePage);
//        }

//        public async Task DeleteEntityAsync(IEntity entity, CancellationToken cancellationToken = default)
//        {
//            var pageId = entity.NotionPageId;
//            await this.UpdatePageAsync(pageId, new PagesUpdateParameters
//            {
//                Archived = true
//            });
//        }

//        private async Task<Dictionary<string, PropertyValue>> GetNotionProperties(IEntity entity, CancellationToken cancellationToken = default)
//        {
//            throw new NotImplementedException();


//            //var properties = new Dictionary<string, PropertyValue>();
//            //var entityType = entity.GetType();
//            //var entityProperties = entityType.GetProperties();

//            //foreach (var prop in entityProperties)
//            //{
//            //    var notionAttr = prop.GetCustomAttribute<NotionPropertyAttribute>();
//            //    if (notionAttr == null) continue;

//            //    var value = prop.GetValue(entity);
//            //    if (value == null) continue;

//            //    PropertyValue propertyValue;
//            //    if (prop.PropertyType.IsSubclassOf(typeof(IEntity)))
//            //    {
//            //        propertyValue = await CreateRelationPropertyValue(value, cancellationToken);
//            //    }
//            //    else
//            //    {
//            //        propertyValue = CreatePropertyValue(value, prop.PropertyType);
//            //    }

//            //    properties.Add(notionAttr.Name, propertyValue);
//            //}

//            //return properties;
//        }

//        private PropertyValue CreatePropertyValue(object value, Type propertyType)
//        {
//            if (propertyType == typeof(string))
//            {
//                return new TitlePropertyValue
//                {
//                    Title = new List<RichTextBase>
//                    {
//                        new RichTextText
//                        {
//                            Text = new Text
//                            {
//                                Content = value as string
//                            }
//                        }
//                    }
//                };
//            }
//            if (propertyType == typeof(DateTime))
//            {
//                return new DatePropertyValue
//                {
//                    Date = new Date
//                    {
//                        Start = (DateTime)value
//                    }
//                };
//            }
//            if (propertyType == typeof(bool))
//            {
//                return new CheckboxPropertyValue
//                {
//                    Checkbox = (bool)value
//                };
//            }
//            if (propertyType == typeof(int) || propertyType == typeof(double) || propertyType == typeof(decimal))
//            {
//                return new NumberPropertyValue
//                {
//                    Number = Convert.ToDouble(value)
//                };
//            }
//            if (propertyType == typeof(Uri))
//            {
//                return new UrlPropertyValue
//                {
//                    Url = value.ToString()
//                };
//            }
//            if (propertyType == typeof(IEnumerable<string>))
//            {
//                return new MultiSelectPropertyValue
//                {
//                    MultiSelect = ((IEnumerable<string>)value).Select(v => new SelectOption { Name = v }).ToList()
//                };
//            }
//            if (propertyType == typeof(string[]))
//            {
//                return new MultiSelectPropertyValue
//                {
//                    MultiSelect = ((string[])value).Select(v => new SelectOption { Name = v }).ToList()
//                };
//            }

//            throw new NotSupportedException($"Property type {propertyType} is not supported");
//        }

//        private async Task<PropertyValue> CreateRelationPropertyValue(IEntity entity, CancellationToken cancellationToken)
//        {
//            var relationPage = await this.RetrievePageAsync(entity.NotionPageId);
//            return new RelationPropertyValue
//            {
//                Relation = new List<ObjectId>
//                {
//                    new ObjectId { Id = relationPage.Id }
//                }
//            };
//        }

//        public async Task CreateDatabasesAsync(Dictionary<string, Type> modelDefinitions)
//        {
//            var pageId = await CreateRootPageAsync();

//            foreach (var modelDefinition in modelDefinitions)
//            {
//                var modelName = modelDefinition.Key;
//                var modelType = modelDefinition.Value;
//                await CreateDatabaseAsync(pageId, modelName, modelType);

//                break;
//            }
//        }


//        private async Task<string> CreateRootPageAsync()
//        {
//            throw new NotImplementedException();

//            //var currentDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

//            //var newPage = new PagesCreateParameters
//            //{
//            //    Parent = new ParentPageInput
//            //    {
//            //        PageId = _rootPageId // Replace with your root database ID
//            //    },
//            //    Properties = new Dictionary<string, PropertyValue>
//            //    {
//            //        {
//            //            "title", new TitlePropertyValue
//            //            {
//            //                Title = new List<RichTextBase>
//            //                {
//            //                    new RichTextText
//            //                    {
//            //                        Text = new Text
//            //                        {
//            //                            Content = currentDate
//            //                        }
//            //                    }
//            //                }
//            //            }
//            //        }
//            //    },
//            //    Icon = new EmojiObject
//            //    {
//            //        Emoji = "📅"
//            //    }
//            //};

//            //var createdPage = await this.CreatePageAsync(newPage);
//            //_rootPageId = createdPage.Id;
//            //return createdPage.Id;
//        }

//        public class PageIcon : IPageIcon
//        {
//            public string Type { get; set; }
//            public string Emoji { get; set; }
//        }

//        private async Task CreateDatabaseAsync(string pageId, string modelName, Type modelType)
//        {
//            var newDatabase = new DatabasesCreateParameters
//            {
//                Parent = new ParentPageInput
//                {
//                    PageId = pageId
//                },
//                Title = new List<RichTextBaseInput>
//        {
//            new RichTextTextInput
//            {
//                Text = new Text
//                {
//                    Content = modelName
//                }
//            }
//        },
//                Properties = GenerateDatabaseProperties(modelType),
//                Icon = new EmojiObject
//                {
//                    Emoji = "📁"
//                }
//            };

//            await this.CreateDatabaseAsync(newDatabase);
//        }

//        private Dictionary<string, IPropertySchema> GenerateDatabaseProperties(Type modelType)
//        {
//            var properties = new Dictionary<string, IPropertySchema>();

//            properties.Add("Title", new TitlePropertySchema() { Title = new Dictionary<string, object>() });

//            var modelProperties = modelType.GetProperties();
//            foreach (var prop in modelProperties)
//            {
//                IPropertySchema databaseProperty;

//                if (prop.Name == "Id") continue;

//                if (prop.PropertyType == typeof(string))
//                {
//                    databaseProperty = new RichTextPropertySchema();
//                    (databaseProperty as RichTextPropertySchema).RichText = new Dictionary<string, object>();
//                }
//                else if (prop.PropertyType == typeof(DateTime))
//                {
//                    databaseProperty = new DatePropertySchema();
//                    (databaseProperty as DatePropertySchema).Date = new Dictionary<string, object>();
//                }
//                else if (prop.PropertyType == typeof(bool))
//                {
//                    databaseProperty = new CheckboxPropertySchema();
//                    (databaseProperty as CheckboxPropertySchema).Checkbox = new Dictionary<string, object>();
//                }
//                else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(double) || prop.PropertyType == typeof(decimal))
//                {
//                    databaseProperty = new NumberPropertySchema();
//                    (databaseProperty as NumberPropertySchema).Number = new Number();
//                    (databaseProperty as NumberPropertySchema).Number.Format = "number_with_commas";
//                }
//                else if (prop.PropertyType == typeof(Uri))
//                {
//                    databaseProperty = new UrlPropertySchema();
//                    (databaseProperty as UrlPropertySchema).Url = new Dictionary<string, object>();
//                }
//                else if (prop.PropertyType == typeof(IEnumerable<string>) || prop.PropertyType == typeof(string[]))
//                {
//                    databaseProperty = new MultiSelectPropertySchema();
//                    (databaseProperty as MultiSelectPropertySchema).MultiSelect = new OptionWrapper<MultiSelectOptionSchema>();
//                }
//                else
//                {
//                    continue;
//                    //throw new NotSupportedException($"Property type {prop.PropertyType} is not supported");
//                }

//                properties.Add(prop.Name, databaseProperty);
//            }

//            return properties;
//        }
//    }

//}