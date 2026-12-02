using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class LeaveTypes
{
	public class LeaveType
	{
		public string LeaveCode { get; set; }

		public string LeaveName { get; set; }
	}

	public List<LeaveType> leaveTypes { get; set; }

	public LeaveTypes(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT [LeaveCode],  [LeaveName]  FROM (\r\n                                SELECT 'AD' [LeaveCode], 'Absence' [LeaveName] \r\n                                UNION\r\n                                SELECT 'LD' [LeaveCode], 'Annual Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'FA' [LeaveCode], 'Anual Leave Financial Adjustment' [LeaveName] \r\n                                UNION\r\n                                SELECT 'BC' [LeaveCode], 'Bargain Council Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'BL' [LeaveCode], 'Business Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'CL' [LeaveCode], 'Casual Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'CC' [LeaveCode], 'Child Care' [LeaveName] \r\n                                UNION\r\n                                SELECT 'DL' [LeaveCode], 'Compassionate leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'CA' [LeaveCode], 'Court Accused' [LeaveName] \r\n                                UNION\r\n                                SELECT 'CW' [LeaveCode], 'Court Witness' [LeaveName] \r\n                                UNION\r\n                                SELECT 'PH' [LeaveCode], 'Credited leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'DE' [LeaveCode], 'Does not exist' [LeaveName] \r\n                                UNION\r\n                                SELECT 'EF' [LeaveCode], 'Early Finish' [LeaveName] \r\n                                UNION\r\n                                SELECT 'XL' [LeaveCode], 'Exam Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'FR' [LeaveCode], 'Family Responsibility' [LeaveName] \r\n                                UNION\r\n                                SELECT 'HJ' [LeaveCode], 'Hajj' [LeaveName] \r\n                                UNION\r\n                                SELECT 'LF' [LeaveCode], 'In Lieu Of Flexi time' [LeaveName] \r\n                                UNION\r\n                                SELECT 'LO' [LeaveCode], 'In Lieu Of Overtime' [LeaveName] \r\n                                UNION\r\n                                SELECT 'IP' [LeaveCode], 'In Lieu Of Payment' [LeaveName] \r\n                                UNION\r\n                                SELECT 'ID' [LeaveCode], 'Injury on Duty' [LeaveName] \r\n                                UNION\r\n                                SELECT 'IX' [LeaveCode], 'Institute Exams' [LeaveName] \r\n                                UNION\r\n                                SELECT 'IC' [LeaveCode], 'Intercompany leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'LS' [LeaveCode], 'Late Start' [LeaveName] \r\n                                UNION\r\n                                SELECT 'LE' [LeaveCode], 'Late Start Early Finish' [LeaveName] \r\n                                UNION\r\n                                SELECT 'LL' [LeaveCode], 'Long Service Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'MR' [LeaveCode], 'Marriage' [LeaveName] \r\n                                UNION\r\n                                SELECT 'ML' [LeaveCode], 'Maternity Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'MU' [LeaveCode], 'Maternity Leave - Unpaid' [LeaveName] \r\n                                UNION\r\n                                SELECT 'MT' [LeaveCode], 'Military Training' [LeaveName] \r\n                                UNION\r\n                                SELECT 'MO' [LeaveCode], 'Moving Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'OD' [LeaveCode], 'Occupational Disease' [LeaveName] \r\n                                UNION\r\n                                SELECT 'PT' [LeaveCode], 'Paternity Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'UP' [LeaveCode], 'Parental Leave - Unpaid' [LeaveName] \r\n                                UNION\r\n                                SELECT 'PU' [LeaveCode], 'Pilgrimage Leave - Unpaid' [LeaveName] \r\n                                UNION\r\n                                SELECT 'PL' [LeaveCode], 'Pilgrimage Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'PY' [LeaveCode], 'Public Holiday' [LeaveName] \r\n                                UNION\r\n                                SELECT 'RT' [LeaveCode], 'Repatriation' [LeaveName] \r\n                                UNION\r\n                                SELECT 'RD' [LeaveCode], 'Roster Day Off' [LeaveName] \r\n                                UNION\r\n                                SELECT 'SD' [LeaveCode], 'Sick Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'SK' [LeaveCode], 'Skills Development Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'SR' [LeaveCode], 'Social Responsibility Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'SL' [LeaveCode], 'Special (Other) Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'SP' [LeaveCode], 'Sports' [LeaveName] \r\n                                UNION\r\n                                SELECT 'SY' [LeaveCode], 'Study Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'SS' [LeaveCode], 'Suspension' [LeaveName] \r\n                                UNION\r\n                                SELECT 'TA' [LeaveCode], 'Top Achiever Recognition' [LeaveName] \r\n                                UNION\r\n                                SELECT 'TU' [LeaveCode], 'Trade Union Training' [LeaveName] \r\n                                UNION\r\n                                SELECT 'UB' [LeaveCode], 'Union Business' [LeaveName] \r\n                                UNION\r\n                                SELECT 'UL' [LeaveCode], 'Unpaid Leave' [LeaveName] \r\n                                UNION\r\n                                SELECT 'VP' [LeaveCode], 'Visa Run - Paid' [LeaveName] \r\n                                UNION\r\n                                SELECT 'VU' [LeaveCode], 'Visa Run - Unpaid' [LeaveName] \r\n                                UNION\r\n                                SELECT [CODE] [LeaveCode] ,[DESCRIPTION] [LeaveName] FROM USERDEFINEDLEAVETYPES WHERE PAYROLLID = @PayrollId\r\n                                ) \r\n                                LT ORDER BY LeaveCode\r\n                                ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		leaveTypes = Infrastructure.DataTableToList<LeaveType>(table);
	}

	public LeaveType FindByCode(string _LeaveCode)
	{
		LeaveType result = new LeaveType();
		LeaveType leaveType = leaveTypes.Where((LeaveType p) => p.LeaveCode == _LeaveCode).FirstOrDefault();
		if (leaveType != null)
		{
			result = leaveType;
		}
		return result;
	}

	public bool CheckExists(string _LeaveCode)
	{
		LeaveType leaveType = leaveTypes.Where((LeaveType p) => p.LeaveCode == _LeaveCode).FirstOrDefault();
		if (leaveType != null)
		{
			return true;
		}
		return false;
	}
}
