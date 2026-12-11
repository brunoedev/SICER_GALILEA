namespace SICER.EXT.TOSAP.Libreria.Enums.UriColl
{
    public enum oFundMethodEnum
    {
        SearchFunds = 0,
        RegisterFund = 1,
        UpdateFund = 2,
        DeleteFund = 3,

        GetFundTransactions = 10,
        RegistrerFundTransac = 11,
        SendFundAlert = 12,

        SearchTpFunds = 20,
        RegisterTpFund = 21,
        UpdateTpFund = 22,
        DeleteTpFund = 23,
        CommitTpBalance = 24,
        GetTpFundTransactions = 25,
        RegistrerTpFundTransac = 26,
        TransferTpFund = 27,
        ReturnTpFund = 28,

        SearchFundRequests = 30,
        RegisterFundRequest = 31,
        UpdateFundRequest = 32,
        DeleteFundRequest = 33,
        SendFundRequest = 34,
        RejectFundRequest = 35,
        CancelFundRequest = 36,
        CloseFundRequest = 37,
        UncommitTpBalance = 38,

        RegisterFundRefundWithExpenses = 39,
        ExecuteFundRefund = 40,
        UpdateFundRefund = 41,
        DeleteFundRefund = 42,

    }
}
