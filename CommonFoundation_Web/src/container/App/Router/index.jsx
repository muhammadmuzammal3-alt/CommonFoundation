import React from "react";
import { connect } from "react-redux";
import { Route, Switch } from "react-router-dom";
import MainWrapper from "../MainWrapper";
import PrivateRoute from "./PrivateRoute";
import LogIn from "../../Views/Login/index";
import WrappedRoutes from "./WrappedRoutes";
import NotFound404 from "../../DefaultPage/404/index";
import ResetPassword from "../../Views/ResetPassword/index";
import ChangePasswordForm from "../../Views/ChangePassword/index";
import EmailConfirmation from "../../Views/EmailConfimation/index";

const RouterWrapper = (props) => {
  return (
    <MainWrapper>
      <main>
        <Switch>
          <Route exact path="/" component={LogIn} />
          <Route
            path="/email_confirmation/:queryparam"
            component={EmailConfirmation}
          />
          <Route path="/404" component={NotFound404} />
          <Route path="/log_in" component={LogIn} />
          <Route path="/change_password" component={ChangePasswordForm} />
          <Route path="/reset_password" component={ResetPassword} />
          <PrivateRoute path="/" component={WrappedRoutes} {...props} />
        </Switch>
      </main>
    </MainWrapper>
  );
};

const mapStateToProps = (state) => {
  return {
    permissions: state.user,
    privilidges: state.authentication.privilidges,
    isAuthenticated: state.authentication.isAuthenticated,
  };
};

export default connect(mapStateToProps)(React.memo(RouterWrapper));
