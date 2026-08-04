import React, { useContext, useEffect } from "react";
import { compose } from "redux";
import { connect } from "react-redux";
import { Route, Redirect, withRouter } from "react-router-dom";
import { systemActions } from "../../../redux/actions";
import { NavigateToDefault } from "../../../system/history";
import { SCREEN_PRIVILIDGES } from "../../../system/global-enums";
import { GlobalContext } from "../../../system/Context/GlobalState";
import { Applications } from "./WrappedRoutes/applications";

const PrivateRoute = ({ component: Component, ...rest }) => {
  const { changeScreenName, changePrivilidges, changeScreenPrivilidges } =
    useContext(GlobalContext);

  const isUserLoggedIn = (isAuthenticated) => isAuthenticated;

  const isScreenAuthorized = (rests) => {
    try {
      const allPrivilidges = [...rests.privilidges];
      const defaultScreenName = rests.location.state.name;
      if (
        defaultScreenName === "dashboard" ||
        defaultScreenName === "preferences" ||
        defaultScreenName === "home" ||
        defaultScreenName === "devexpressReport"
      ) {
        return true;
      }
      const screenItem = allPrivilidges.find(
        (f) => f.screenName === defaultScreenName
      );

      if (
        screenItem &&
        screenItem.screenPriviliges !== SCREEN_PRIVILIDGES.NONE
      ) {
        return true;
      }
    } catch (e) {
      rests.history.replace("/notfound", { name: "notFound" });
    }

    return false;
  };

  useEffect(() => {
    rest.selectedRows([]);
    if (rest.filterExpression.length > 1) rest.clearFilter(true);
    try {
      const allPrivilidges = [...rest.privilidges];
      const defaultScreenName = rest.location.state.name;
      const screenItem = allPrivilidges.find(
        (f) => f.screenName === defaultScreenName
      );

      if (screenItem) {
        changeScreenName(defaultScreenName);
        changeScreenPrivilidges(screenItem.screenPriviliges);
        changePrivilidges(screenItem.screenElementPriviliges);
      }
    } catch (e) {
      NavigateToDefault(rest.history, Applications, rest.applicationList[0]);
    }
    // eslint-disable-next-line
  }, [rest.location]);

  return (
    <Route
      {...rest}
      // eslint-disable-next-line no-nested-ternary
      render={(props) =>
        isUserLoggedIn(rest.isAuthenticated) ? (
          isScreenAuthorized(rest) ? (
            <Component {...props} {...rest} />
          ) : (
            <Redirect
              to={{ pathname: "/404", state: { from: props.location } }}
            />
          )
        ) : (
          <Redirect to={{ pathname: "/", state: { from: props.location } }} />
        )
      }
    />
  );
};

const mapStateToProps = (state) => ({
  filterExpression: state.system.filterExpression,
  applicationList: state.authentication.applicationsList,
});

export default compose(
  withRouter,
  connect(mapStateToProps, (dispatch) => ({
    selectedRows: (data) => dispatch(systemActions.selectedRows(data)),
    clearFilter: (data) => dispatch(systemActions.clearFilterBanner(data)),
  }))
)(PrivateRoute);
