import React from "react";
import { useTranslation } from "react-i18next";
import Protect from "../RBAC-HOC/Wrapper";

const FormInputWrapper = (props) => {
  const { t } = useTranslation("common");

  return (
    <div className=" col-md-6 col-sm-6 col-12">
      <div className="form__form-group">
        <span className="form__form-group-label">{t(props.label)}</span>
        {props.isRequired ? <span className="required-class"> *</span> : ""}
        <div className="form__form-group-field">
          <div className="form__form-group-input-wrap">
            <Protect itemType={props.itemType} itemName={props.itemName}>
              {props.children}
            </Protect>
          </div>
        </div>
      </div>
    </div>
  );
};

export default FormInputWrapper;
