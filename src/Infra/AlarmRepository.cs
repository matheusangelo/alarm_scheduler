using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace AlarmService
{
    public class AlarmRepository
    {
        private readonly string _connectionString;

        public AlarmRepository()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["OracleDb"].ConnectionString;
        }

        public List<Alarm> GetActiveAlarms()
        {
            var alarms = new List<Alarm>();

            using (var conn = new OracleConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {

                    cmd.CommandText = @"
                SELECT ID, EMAIL_TO, FREQUENCY, HOUR,
                       DAY_OF_WEEK, DAY_OF_MONTH, LAST_EXECUTION
                FROM ALARMS
                WHERE ACTIVE = 'Y'
                  AND (
                        LAST_EXECUTION IS NULL
                        OR (
                            FREQUENCY = 'DAILY'
                            AND LAST_EXECUTION < TRUNC(SYSDATE)
                        )
                        OR (
                            FREQUENCY = 'WEEKLY'
                            AND LAST_EXECUTION < TRUNC(SYSDATE, 'IW')
                        )
                        OR (
                            FREQUENCY = 'MONTHLY'
                            AND LAST_EXECUTION < TRUNC(SYSDATE, 'MM')
                        )
                      )";


                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            alarms.Add(new Alarm
                            {
                                Id = reader.GetInt32(0),
                                EmailTo = reader.GetString(1),
                                Frequency = reader.GetString(2),
                                Hour = reader.GetInt32(3),
                                DayOfWeek = reader.IsDBNull(4) ? null : (int?)reader.GetInt32(4),
                                DayOfMonth = reader.IsDBNull(5) ? null : (int?)reader.GetInt32(5),
                                LastExecution = reader.IsDBNull(6) ? null : (DateTime?)reader.GetDateTime(6)
                            });
                        }
                    }
                }
            }

            return alarms;
        }

        public void UpdateLastExecution(int alarmId)
        {
            using (var conn = new OracleConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE ALARMS
                        SET LAST_EXECUTION = SYSDATE
                        WHERE ID = :id";

                    cmd.Parameters.Add("id", alarmId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
