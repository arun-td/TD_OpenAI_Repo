namespace NL2SQL.Prompts
{
    internal static class NL2SQL
    {
        internal static string GetNL2SQLPrompt(string objective,
            Dictionary<string, string> appContext)
        {
           

            var appContextDetails = string.Join(Environment.NewLine, appContext.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
           
            return $"""
                       Objective: {objective}            

                       For
                       {appContextDetails} 

                       You use only the tables and views described in following SCHEMA:
                       {SCHEMA}

                     
                       """;
        }

        internal static string GetSQL2NLPrompt(string objective, string resultJson,
            Dictionary<string, string> appContext)
        {
            var appContextDetails = string.Join(Environment.NewLine, appContext.Select(kvp => $"{kvp.Key}: {kvp.Value}"));

            return $"""
                       Result Json: 
                       {resultJson}            

                       Was generated for the objective: 
                       {objective}

                       For
                       {appContextDetails} 
                       
                       """;
        }

        #region Schema definition        

        internal static string SCHEMA = """
            Clients:

            Table Name: CM.ClientRegister
            Overall, the table provides metadata about clients, including their names, contact information, and associated assets.
           
            Schema:
            col_name,comment
            ClientId, This is a unique identifier for each client in the table, used for tracking and referencing.
            ClientName, This column contains the name of the client, which could be an individual or an organization.
            

            Assets:

            Table Name: CC.AssetMaster
            Overall, the table provides metadata about all assets including their types, company asset id, clients.

            Key attributes of the records include:
              ClientId : The records are associated with ClientRegister Table with ClientId as the primary key.
            Schema:
            col_name,comment
            AssetId, This is a unique identifier for each asset in the table, used for tracking and referencing.
            Type, This column specifies the type of asset, such as Property and Fixed. Property assets are further detailed in the PropertyAssetMetadata table. Fixed assets are further detailed in the FixedAssetMetadata table.
            CompanyAssetId, This column contains the company-specific identifier for the asset, which may be used for internal tracking or management purposes.
            ClientId, This is a foreign key that links the asset to a specific client in the ClientRegister table, allowing for association with client-specific information.
            Name, This column contains the name of the asset, which can be used for identification and reference.
                        
            Property Assets:

            Table Name: CC.PropertyAssetMetadata

            Overall, the table provides metadata about property assets, including their locations, characteristics, ownership details, and operational information
            Key attributes of the records include:
              AssetId : The records are associated with Assets Table with AssetId as the primary key.
            Schema:
            col_name,comment
            LastLocation, This column likely contains the most recent geographical location or address of the property asset.
            Areas, This could refer to the different areas or regions that the property asset encompasses or is associated with.
            BuildDate, This column indicates the date when the property asset was constructed or built.
            PropertyType, This specifies the category of the property, such as residential, commercial, industrial, etc.
            OwnershipType, This column denotes the type of ownership, which could include options like freehold, leasehold, or other forms of property ownership.
            OperatingHours, This indicates the hours during which the property asset is operational or accessible.
            AssetId, This is a unique identifier for each property asset in the table, used for tracking and referencing.


            Fixed Assets:

            Table Name: CC.FixedAssetMetadata
            Overall, the table provides metadata about fixed assets, including their types, locations, and operational details.
            Key attributes of the records include:
              AssetId : The records are associated with Assets Table with AssetId as the primary key.

            Schema:
            col_name,comment
            AssetId, This is a unique identifier for each fixed asset in the table, used for tracking and referencing.
            SerialNumber, This column contains the serial number of the fixed asset, which is often used for identification and warranty purposes.
            ManufacturedDate, This column indicates the date when the fixed asset was manufactured or produced.
            LastLocation, This column likely contains the most recent geographical location or address of the fixed asset.
            Manufacturer, This column specifies the name of the manufacturer or company that produced the fixed asset.
            Model, This column contains the model name or number of the fixed asset, which can be used to identify its specifications and features.
            Description, This column provides a brief description of the fixed asset, detailing its characteristics or purpose.
            PurchaseDate, This column indicates the date when the fixed asset was purchased or acquired.
            ExpectedUsefulLife, This column specifies the expected useful life of the fixed asset, which is the period during which it is anticipated to be functional and valuable.
            AssetClass, This column categorizes the fixed asset into a specific class or type, which can be used for accounting and management purposes.
            InstallationDate, This column indicates the date when the fixed asset was installed or put into operation.
            PurchaseCost, This column contains the cost incurred to purchase the fixed asset, which is important for financial records and depreciation calculations.
            DisposedDate, This column indicates the date when the fixed asset was disposed of or retired from service.

            """;

        #endregion

      
    }
}
