import React from "react";
import CommonFoundationApplication from "../../../../applications/CommonFoundation/CommonFoundation";
import TransactionServerApplication from "../../../../applications/TransactionServer/TransactionServer";
import TotalCareApplication from "../../../../applications/TotalCare/TotalCare";
import ReportsManager from "../../../../applications/ReportsManager/ReportsManager";

import { routesExtensions } from "../../../../constants";

export const Applications = [
  {
    title: "transaction_server", // Translation key
    tabId: "transactionServerTab", // Tab id to toggle tabs
    routeExtention: routesExtensions.TRANSACTION_SERVER, // Route extention append in every route URL related to its application
    defaultRoute: {
      // This default route render when application first render in new tab
      pathname: `/${routesExtensions.TRANSACTION_SERVER}/home`,
      state: { name: "home" },
    },
    applicationComponent: <TransactionServerApplication />, // Application component
  },
  {
    title: "common_foundation",
    tabId: "commonFoundationTab",
    routeExtention: routesExtensions.COMMON_FOUNDATION,
    defaultRoute: {
      pathname: `/dashboard`,
      state: { name: "dashboard" },
    },
    applicationComponent: <CommonFoundationApplication />,
  },
  {
    title: "total_care",
    tabId: "totalCareTab",
    routeExtention: routesExtensions.TOTAL_CARE,
    defaultRoute: {
      pathname: `/${routesExtensions.TOTAL_CARE}/home`,
      state: { name: "home" },
    },
    applicationComponent: <TotalCareApplication />,
  },
  {
    title: "reports_manager",
    tabId: "reportsManagerTab",
    routeExtention: routesExtensions.REPORTS_MANAGER,
    defaultRoute: {
      pathname: `/${routesExtensions.REPORTS_MANAGER}/home`,
      state: { name: "home" },
    },
    applicationComponent: <ReportsManager />,
  },
];
export const DefaultApplication = {
  title: "common_foundation",
  tabId: "commonFoundationTab",
};
