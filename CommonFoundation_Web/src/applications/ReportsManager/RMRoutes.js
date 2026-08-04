import React from "react";
import UploadReportPage from "./Views/UploadReport/UploadReportPage";
import PreferencePage from "../CommonFoundation/Views/Preferences/PreferencePage";
import DefaultScreen from "./Views/DefaultScreen/DefaultScreen";
import { routesExtensions } from "../../constants";
import { SCREENS_IDS } from "../../system/global-enums";

const ReportsManagerRoutes = [
  {
    route: `/${routesExtensions.REPORTS_MANAGER}/home`,
    name: "home",
    title: "home",
    icon: <i className="fas fa-book" />,
    component: DefaultScreen,
    screenId: 76,
  },
  {
    route: `/${routesExtensions.REPORTS_MANAGER}/UploadReport`,
    name: "adminReports",
    title: "upload_report",
    icon: <i className="fas fa-upload"></i>,
    component: UploadReportPage,
    screenId: SCREENS_IDS.UPLOAD_REPORT_SCREEN_ID,
  },
  {
    route: `/Locale`,
    name: "preferences",
    title: "preferences",
    icon: <i className="fas fa-book" />,
    component: PreferencePage,
    screenId: 50,
  },
];
export default ReportsManagerRoutes;
