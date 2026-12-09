using System.Data.SqlClient;
using System.Data;


namespace database_1
{
    internal class DataOperations
    {
        SqlConnection _con = new SqlConnection(
            "Data Source=KLABSQLW19S1,49172;" +
            "Initial Catalog=EvanSchool;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True");

        SqlDataAdapter _adapter;
        DataTable _dt;

        private void GenerationCommand(string SelectCommand)
        {
            _adapter = new SqlDataAdapter(SelectCommand, _con);
            _con.Open();
            SqlCommandBuilder _cmdBuilder = new SqlCommandBuilder(_adapter);
            _adapter.DeleteCommand = _cmdBuilder.GetDeleteCommand(true);
            _adapter.InsertCommand = _cmdBuilder.GetInsertCommand(true);
            _adapter.UpdateCommand = _cmdBuilder.GetUpdateCommand(true);
        }

        public DataTable GetData(string SelectCommand)
        {
            GenerationCommand(SelectCommand);
            _dt = new DataTable();
            _adapter.Fill(_dt);
            return _dt;
        }

        //public int SavaAll(DataTable dt)
        //{
            
        //}
    }
}