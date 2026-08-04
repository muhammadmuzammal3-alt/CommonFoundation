import { suspectTransaction } from "./suspectTransaction.reducers";
import { detailedTransactions } from "./detailedTransactions.reducers";
import { dailyTransactions } from "./dailyTransactions.reducers";
import { dailyCardPaymentTransactions } from "./dailyCardPaymentTransactions.reducers";
import { dailyRequestedTransactions } from "./dailyRequestedTransactions.reducers";
import { dailyDispensedPiecesPerDenomination } from "./dailyDispensedPiecesPerDenomination.reducers";

export default {
  suspectTransaction,
  detailedTransactions,
  dailyTransactions,
  dailyCardPaymentTransactions,
  dailyRequestedTransactions,
  dailyDispensedPiecesPerDenomination,
};
