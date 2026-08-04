import React, { useState, useEffect, useRef, useMemo } from "react";
import { Button } from "reactstrap";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import EyeIcon from "mdi-react/EyeIcon";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import KeyVariantIcon from "mdi-react/KeyVariantIcon";
import { withRouter, NavLink } from "react-router-dom";
import AccountOutlineIcon from "mdi-react/AccountOutlineIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { loginConstants } from "../../../constants";
import { NavigateToDefault } from "../../../system/history";
import { loginActions, systemActions } from "../../../redux/actions";
import { Applications } from "../../App/Router/WrappedRoutes/applications";
import { customToast } from "../../../shared";
import { getItemFromStorage, setItemToStorage } from "../../../system";

const LogInForm = (props) => {
  const { t, i18n } = useTranslation("common");

  let { supportedLanguages, defaultLanguage } = window.config;

  const loginClick = useRef(0);
  const loginSpinner = useMemo(
    () => props.spinnerActions.findIndex((f) => f === loginConstants.LOGIN),
    [props.spinnerActions]
  );

  //You can Extract any data OR Function that this component receive as PROPS
  const {
    authentication: { isAuthenticated, applicationsList, columnPreferences },
  } = props;

  const [showPassword, setShowPassword] = useState(false);
  const showPasswordToggle = () => {
    setShowPassword(!showPassword);
  };

  const changeLanguage = (event) => {
    i18n.changeLanguage(event.target.value);
    setItemToStorage("locale", event.target.value);
  };

  // when user clicks on Login button
  const handleSubmit = (event, values) => {
    props.onLoginClick({ ...values });
    loginClick.current = 1;
  };

  // navigate to screen after login
  useEffect(() => {
    if (!applicationsList) {
      customToast(t("no_application_allowed"), toast.TYPE.ERROR);
    }
    if (isAuthenticated && loginClick.current && applicationsList) {
      const currentApplicationTitle = applicationsList[0];
      NavigateToDefault(props.history, Applications, currentApplicationTitle);

      const locale = getItemFromStorage("locale");
      i18n.changeLanguage(locale).then(() => {});
      props.UpdateColumnPreferences(columnPreferences);
    }
    // eslint-disable-next-line
  }, [props.authentication]);

  useEffect(() => {
    i18n.changeLanguage(defaultLanguage.value);
    setItemToStorage("locale", defaultLanguage.value);
    // eslint-disable-next-line
  }, [defaultLanguage]);

  return (
    <AvForm
      className="form form_Display_Flex login-form"
      onValidSubmit={handleSubmit}
    >
      <div className="form__form-group">
        <span className="form__form-group-label">{t("user_name")}</span>
        <div className="form__form-group-field">
          <div className="form__form-group-icon">
            <AccountOutlineIcon />
          </div>
          <div className="input-without-border-radius">
            <AvField
              type="text"
              name="userName"
              required
              className="input-without-border-radius"
            />
          </div>
        </div>
      </div>
      <div className="form__form-group">
        <span className="form__form-group-label">{t("password")}</span>
        <div className="form__form-group-field">
          <div className="form__form-group-icon">
            <KeyVariantIcon />
          </div>
          <div className="input-without-border-radius">
            <AvField
              type={showPassword ? "text" : "password"}
              name="password"
              required
              className="input-without-border-radius"
            />
          </div>
          <button
            type="button"
            className={`form__form-group-button${
              showPassword ? " active" : ""
            }`}
            onClick={showPasswordToggle}
          >
            <EyeIcon />
          </button>
          <div className="account__forgot-password">
            <NavLink to="/reset_password">{t("forgot_password")}</NavLink>
          </div>
        </div>
      </div>
      <div className="form__form-group">
        <span className="form__form-group-label">{t("locale")}</span>
        <div className="form__form-group-field">
          <div className="input-without-border-radius">
            <AvField
              type="select"
              name="locale"
              onChange={changeLanguage}
              className="react-select theme-light react-select__control input-without-border-radius"
            >
              <option value="" disabled>
                {t("select")}
              </option>
              {supportedLanguages.map((lng) => (
                <option key={lng.value} value={lng.value}>
                  {lng.name}
                </option>
              ))}
            </AvField>
          </div>
        </div>
      </div>
      <div className="form__form-group mt-3">
        <div className="form__form-group-field">
          <div className="account__btns ml-0">
            {loginSpinner > -1 ? (
              <div className=" account__btn text-center login_spinner">
                <LoadingIcon fill="#70bbfd" />
              </div>
            ) : (
              <Button
                className="account__btn mb-0"
                type="submit"
                color="primary"
              >
                {t("login")}
              </Button>
            )}
          </div>
        </div>
      </div>
    </AvForm>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  authentication: state.authentication,
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  onLoginClick: (data) => dispatch(loginActions.login(data)),
  UpdateColumnPreferences: (data) =>
    dispatch(systemActions.updateColumnPreferences(data)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(withRouter(LogInForm));
