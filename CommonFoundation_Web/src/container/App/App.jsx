import React, { Suspense, useEffect } from "react";
import i18n from "i18next";
import PropTypes from "prop-types";
import { connect } from "react-redux";
import { Router } from "react-router-dom";
import "bootstrap/dist/css/bootstrap.css";
import "../../scss/app.scss";
import { createBrowserHistory } from "history";
import { I18nextProvider } from "react-i18next";
import { createMuiTheme, ThemeProvider } from "@material-ui/core/styles";
import RouterWrapper from "./Router";
import { config as i18nextConfig } from "../../translations";
import { GlobalProvider } from "../../system/Context/GlobalState";
import { getItemFromStorage } from "../../system";
import { userPreferencesActions } from "../../redux/actions";
import { Resources } from "./Utility";

i18n.init(i18nextConfig);

const History = createBrowserHistory();

const ThemeComponent = ({ children, themeName }) => {
  const theme = createMuiTheme({
    palette: {
      type: themeName === "theme-dark" ? "dark" : "light",
    },
  });

  return <ThemeProvider theme={theme}>{children}</ThemeProvider>;
};

ThemeComponent.propTypes = {
  children: PropTypes.shape().isRequired,
  themeName: PropTypes.string.isRequired,
};

const ConnectedThemeComponent = connect((state) => ({
  themeName: state.theme.className,
}))(ThemeComponent);

const App = (props) => {
  useEffect(() => {
    if (Object.keys(props.translation).length > 0) {
      let resources = Resources(i18nextConfig.resources, props.translation);
      
      i18n.init({ ...i18nextConfig, resources: resources });
      i18n.changeLanguage(getItemFromStorage("locale") || "en");
    }
  }, [props.translation]);

  useEffect(() => {
    props.getTranslations();
    // eslint-disable-next-line
  }, []);

  return (
    <Suspense fallback={null}>
      <GlobalProvider>
        <Router history={History}>
          <I18nextProvider i18n={i18n}>
            <ConnectedThemeComponent>
              <RouterWrapper />
            </ConnectedThemeComponent>
          </I18nextProvider>
        </Router>
      </GlobalProvider>
    </Suspense>
  );
};

const mapStateToProps = (state) => ({
  translation: state.userPreferences.translation,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getTranslations: () => dispatch(userPreferencesActions.getTranslations()),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(App);
