import React from "react";
import { useTranslation } from "react-i18next";
import LogInForm from "./LoginForm";

const LogIn = () => {
  const { t } = useTranslation("common");
  return (
    <div className="account account--not-photo">
      <div className="account__wrapper">
        <div className="account__card">
          <div className="account__head">
            <h3 className="account__title">
              <span className="account__logo">
                <span className="account__logo-accent">
                  {t("login_form_title")}
                </span>
              </span>
            </h3>
          </div>
          <LogInForm />
        </div>
      </div>
    </div>
  );
};

export default LogIn;
