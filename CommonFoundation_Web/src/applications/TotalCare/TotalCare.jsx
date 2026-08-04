import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { Route } from "react-router-dom";
import Layout from "../../container/Layout";
import routes from "./TCRoutes";
import { SCREEN_PRIVILIDGES, APPLICATION } from "../../system/global-enums";

const TotalCare = (props) => {
  const CategorySequence = {
    commonCategory: ["tc_dashboard", "services_and_rules"],
    monitoring: ["consoles", "all_messages"],
    messageConfiguration: [
      "global_messages",
      "global_categories",
      "catalogue_configuration",
      "catalogue_message_configuration",
    ],
    spConfiguration: ["tc_service_points"],
    uptime: ["downtime_messages_lists"],
    uptimeInsights: [
      "sp_uptime_basic",
      "service_availability",
      "sp_availability",
    ],
    alerts: ["alert_templates", "alerts_setup", "alerts_history"],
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
        if (report.applicationId === APPLICATION.TOTAL_CARE) {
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
      title: "uptime",
      icon: <i className="fas fa-stopwatch" />,
      subMenu: makeMenu(CategorySequence.uptime),
      subMenuCategory: {
        type: "category",
        title: "uptime_insights",
        icon: <i className="fas fa-stopwatch" />,
        subMenu: makeMenu(CategorySequence.uptimeInsights),
      },
    },
    {
      type: "category",
      title: "monitoring",
      icon: <i className="fas fa-cog" />,
      subMenu: makeMenu(CategorySequence.monitoring),
    },
    {
      type: "category",
      title: "message_configuration",
      icon: <i className="fas fa-envelope" />,
      subMenu: makeMenu(CategorySequence.messageConfiguration),
    },
    {
      type: "category",
      title: "sp_configuration",
      icon: <i className="fas fa-map-marker-alt" />,
      subMenu: makeMenu(CategorySequence.spConfiguration),
    },
    {
      type: "category",
      title: "alerts",
      icon: <i className="fas fa-bell" />,
      subMenu: makeMenu(CategorySequence.alerts),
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

export default connect(mapStateToProps)(TotalCare);
