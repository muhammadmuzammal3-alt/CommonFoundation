import React from "react";
import SuspectTransactionPage from "./Views/SuspectTransaction/SuspectTransactionPage";
import DetailedTransactionsPage from "./Views/DetailedTransactions/DetailedTransactionsPage";
import DailyTransactionsPage from "./Views/DailyTransactions/DailyTransactionsPage";
import DailyCardPaymentTransactionsPage from "./Views/DailyCardPaymentTransactions/DailyCardPaymentTransactionsPage";
import DailyRequestedTransactionsPage from "./Views/DailyRequestedTransactions/DailyRequestedTransactionsPage";
import DailyDispensedPiecesPerDenominationPage from "./Views/DailyDispensedPiecesPerDenomination/DailyDispensedPiecesPerDenominationPage";

import DefaultScreen from "../../shared/components/DefaultScreen/DefaultScreen";
import PreferencePage from "../CommonFoundation/Views/Preferences/PreferencePage";
import DevexpressReportViewer from "../../shared/components/DevexpressReportViewer/DevexpressReportViewer";
import { routesExtensions } from "../../constants";
import { SCREENS_IDS } from "../../system/global-enums";

const TransactionServerRoutes = [
  {
    route: `/devexpressReport/`,
    name: "devexpressReport",
    icon: <i class="fas fa-file" />,
    component: DevexpressReportViewer,
    screenId: 80,
  },
  {
    route: `/${routesExtensions.TRANSACTION_SERVER}/SuspectTransaction`,
    name: "suspect_transactions",
    title: "suspect_transactions",
    icon: <i className="fas fa-file" />,
    component: SuspectTransactionPage,
    screenId: SCREENS_IDS.SUSPECT_TRANSACTION_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TRANSACTION_SERVER}/DetailedTransaction`,
    name: "detailed_transactions",
    title: "detailed_transactions",
    icon: <i className="fas fa-file" />,
    component: DetailedTransactionsPage,
    screenId: SCREENS_IDS.DETAILED_TRANSACTIONS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TRANSACTION_SERVER}/DailyTransaction`,
    name: "daily_transactions",
    title: "daily_transactions",
    icon: <i className="fas fa-file" />,
    component: DailyTransactionsPage,
    screenId: SCREENS_IDS.DETAILED_TRANSACTIONS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TRANSACTION_SERVER}/DailyCardPaymentTransaction`,
    name: "daily_card_payment_transactions",
    title: "daily_card_payment_transactions",
    icon: <i className="fas fa-file" />,
    component: DailyCardPaymentTransactionsPage,
    screenId: SCREENS_IDS.DAILY_CARD_PAYMENT_TRANSACTIONS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TRANSACTION_SERVER}/DailyRequestedTransaction`,
    name: "daily_requested_transactions",
    title: "daily_requested_transactions",
    icon: <i className="fas fa-file" />,
    component: DailyRequestedTransactionsPage,
    screenId: SCREENS_IDS.DAILY_REQUESTED_TRANSACTIONS_SCREEN_ID,
  },
  {
    route: `/${routesExtensions.TRANSACTION_SERVER}/DailyDispensedPiecesPerDenomination`,
    name: "daily_dispensed_pieces_per_denomination",
    title: "daily_dispensed_pieces_per_denomination",
    icon: <i className="fas fa-file" />,
    component: DailyDispensedPiecesPerDenominationPage,
    screenId: SCREENS_IDS.DAILY_DISPENSED_PIECES_PER_DENOMINATION_SCREEN_ID,
  },
  {
    route: `/Locale`,
    name: "preferences",
    title: "preferences",
    icon: <i className="fas fa-book" />,
    component: PreferencePage,
    screenId: 50,
  },
  {
    route: `/${routesExtensions.TRANSACTION_SERVER}/home`,
    name: "home",
    title: "home",
    icon: <i className="fas fa-book" />,
    component: DefaultScreen,
    screenId: 51,
  },
];
export default TransactionServerRoutes;
