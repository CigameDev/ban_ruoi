using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game02ToolEditor
{

    public class DatabaseFactory
    {
        private GameConfig _config;

        public DatabaseFactory(GameConfig config)
        {
            _config = config;
        }

        public IDataManager getDatabase()
        {
            var databaseType = _config.databaseType;

            IDataManager database = null;

            switch (databaseType)
            {
                case DatabaseEnum.json:
                    //database = new JsonDB();
                    break;
                case DatabaseEnum.pantry:
                    //database = new MyMSSQLDatabase(new CSharpMSSQLDriver());
                    break;
                default:
                    //throw new DatabaseDriverNotImplementedException();
                    break;
            }

            return database;
        }
    }
}