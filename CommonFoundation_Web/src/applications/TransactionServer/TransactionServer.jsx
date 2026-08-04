import React, { useState, useEffect } from "react";
import { Route } from "react-router-dom";
import { connect } from "react-redux";
import Layout from "../../container/Layout";
import routes from "./TSRoutes";
import { SCREEN_PRIVILIDGES, APPLICATION } from "../../system/global-enums";

const TransactionServer = (props) => {
  const CategorySequence = {
    commonCategory: [
      "suspect_transactions",
      "detailed_transactions",
      "daily_transactions",
      "daily_card_payment_transactions",
      "daily_requested_transactions",
      "daily_dispensed_pieces_per_denomination",
    ],
  };

  const makeMenu = (Category) => {
    const currentRoutes = [];
    Category.forEach((categoryName) => {
      props.privilidges.forEach((Screen) => {
        if (Screen.screenPriviliges !== SCREEN_PRIVILIDGES.NONE) {
          const screenItem = routes.find((f) => f.name === Screen.screenName);
          if (categoryName === Screen.screenName) {
            currentRoutes.push(screenItem);
          }
        }
      });
    });
    return currentRoutes;
  };

  const reportMenu = () => {
    const currentRoutes = [];
    if (props.reports) {
      props.reports.forEach((report) => {
        if (report.applicationId === APPLICATION.TRANSACTION_SERVER) {
          currentRoutes.push({
            name: "devexpressReport",
            reportName: report.reportName,
            title: report.reportMenuName,
            value: report.reportAccessor,
            route: `/devexpressReport/${report.reportMenuName}`,
            icon: <i className="fas fa-file" />,
          });
        }
      });
    }
    return currentRoutes;
  };

  const [MENUITEMS] = useState([
    {
      type: "staticLinks",
      subMenu: makeMenu(CategorySequence.commonCategory),
    },
    {
      type: "category",
      title: "reports",
      icon: <i className="fas fa-file" />,
      subMenu: reportMenu(),
    },
  ]);

  useEffect(() => {
    if (props.reports) {
      for (const i in MENUITEMS) {
        if (MENUITEMS[i].title === "reports") {
          MENUITEMS[i].subMenu = reportMenu();
          break; //  Stop this loop, we found it!
        }
      }
    }
    // eslint-disable-next-line
  }, [props.reports]);

  return (
    <div>
      <Layout MENUITEMS={MENUITEMS} />
      <div className="container__wrap container_background">
        {routes.map((prop, key) => {
          return (
            <Route key={key} path={prop.route} component={prop.component} />
          );
        })}
      </div>
    </div>
  );
};

const mapStateToProps = (state) => ({
  privilidges: state.authentication.privilidges,
  reports: state.authentication.reports,
});
export default connect(mapStateToProps, null)(TransactionServer);
