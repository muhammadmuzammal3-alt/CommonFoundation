import React, { useState, useEffect } from "react";
import Select from "react-select";
import { Button } from "reactstrap";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import AlertTemplate from "./AlertTemplate";
import { allSharedComponents } from "../../../../../../shared";
import { AvCheckbox, AvCheckboxGroup } from "availity-reactstrap-validation";
import { systemActions, alertsSetupActions } from "../../../../Redux/Actions";

//You can extract any shared component needed from here.
const { DragableModal } = allSharedComponents;

//Default Form state.
const defaultFormState = {
  code: "",
  shortDescription: "",
  longDescription: "",
  organization: null,
  communicationChannel: null,
};

const CommunicationChannelComponent = (props) => {
  const { t } = useTranslation("common");

  const customStyles = (index) => {
    return {
      container: (provided) => ({
        ...provided,
        ":hover": {
          borderColor: "#4ce1b6 !important",
          boxShadow: "#4ce1b6 !important",
        },
        "z-index": 999 - index,
        ":enabled": {
          borderColor: "#4ce1b6 !important",
          boxShadow: "#4ce1b6 !important",
        },
      }),
      control: (provided, state) => ({
        ...provided,
        border: "1px solid #f2f4f7 !important",
        "z-index": 999 - index,
        ":hover": {
          borderColor: "#4ce1b6 !important",
          boxShadow: "#4ce1b6 !important",
        },
        ":focus": {
          borderColor: "#4ce1b6 !important",
          boxShadow: "#4ce1b6 !important",
        },
      }),
      input: (provided, state) => ({
        ...provided,
        margin: "0px",
        paddingTop: "0px",
        paddingBottom: "0px",
      }),
    };
  };

  const [formModel, setFormModel] = useState(defaultFormState);
  const [templateModal, setTemplateModal] = useState(false);
  const templateModalToggle = (flag) => {
    setTemplateModal(!templateModal); //Used to toggle Import Date Modal.
    setFormModel(defaultFormState);
  };

  const onCheckBoxClick = (e, index) => {
    const list = [...props.formFieldList];
    if (e.target.checked) {
      list[index].isEnable = true;
    } else {
      list[index].isEnable = false;
    }
    props.setFormFieldList(list);
  };

  const handleTemplateChange = (e, index) => {
    const list = [...props.formFieldList];
    list[index].alertTemplate = { ...e };
    props.setFormFieldList(list);
  };

  //Used to close Form  Modal automatically on successfully submit.
  useEffect(() => {
    if (!props.isModalViewFormCloseValue) {
      let object = {
        ids: props.formState.organizations.map((org) => org.id),
      };
      props.getAllTemplatesByOragnization(object);
      setTemplateModal(false);
    }
    props.isModalViewFormClose(true);
    //eslint-disable-next-line
  }, [props.isModalViewFormCloseValue]);

  return (
    <>
      <div className="col-12">
        <div className="form__form-group">
          <span className="form__form-group-label">
            {t("select_communication_channel")}
          </span>
          <div className="form__form-group-field">
            <div className="form__form-group-input-wrap">
              <AvCheckboxGroup
                required={
                  props.formFieldList.some((x) => x.isEnable) || props.required
                    ? false
                    : true
                }
                name="communicationChannelIds"
                className="custom_checkbox"
              >
                {props.formFieldList.map((x, i) => (
                  <div className="row mr-0 d-flex align-items-baseline" key={i}>
                    <div className="col-lg-2 mb-3">
                      <AvCheckbox
                        customInput
                        label={x.commnunicationChannelName}
                        value={x.communicationChannelId}
                        className="chkbox__rtl checkbox-width"
                        onClick={(e) => onCheckBoxClick(e, i)}
                        disabled={props.model.disabled}
                        checked={x.isEnable}
                        id={`${props.name}-${i}`}
                      />
                    </div>
                    <div className="col-lg-6 d-flex align-items-baseline">
                      <span className="mr-3">{t("template")}</span>
                      <Select
                        styles={customStyles(i)}
                        name={`select${i}`}
                        options={props.allTemplates.filter(
                          (f) =>
                            f.communicationChannelId ===
                            x.communicationChannelId
                        )}
                        value={x.alertTemplate}
                        onChange={(e) => handleTemplateChange(e, i)}
                        maxMenuHeight={200}
                        getOptionLabel={(x) => t(x.shortDescription)}
                        getOptionValue={(x) => x.id}
                        className="react-select"
                        classNamePrefix=""
                        isDisabled={!x.isEnable | props.model.disabled}
                      />
                    </div>
                    <div className="col-lg-2">
                      <Button
                        size="sm"
                        type="button"
                        color="primary"
                        className="btn-template"
                        disabled={!x.isEnable || props.model.disabled}
                        onClick={() => {
                          setFormModel({
                            ...defaultFormState,
                            communicationChannelId: x.communicationChannelId,
                          });
                          props.setFormName("");
                          setTemplateModal(true);
                        }}
                      >
                        {t("new")}
                      </Button>
                    </div>
                    <div className="col-lg-2">
                      <Button
                        size="sm"
                        type="button"
                        color="primary"
                        className="btn-template"
                        disabled={!x.isEnable || !!!x.alertTemplate}
                        onClick={() => {
                          setFormModel({
                            ...defaultFormState,
                            ...x.alertTemplate,
                            communicationChannelId: x.communicationChannelId,
                            disabled: true,
                          });
                          props.setFormName("");
                          setTemplateModal(true);
                        }}
                      >
                        {t("preview")}
                      </Button>
                    </div>
                  </div>
                ))}
              </AvCheckboxGroup>
            </div>
          </div>
        </div>
      </div>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={templateModalToggle}
        modal={templateModal}
        headerTitle={t("alert_templates")}
      >
        <AlertTemplate {...props} formModel={formModel} />
      </DragableModal>
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    formState: state.alertsSetup.formState,
    allTemplates: state.alertsSetup.allTemplates,
    isModalViewFormCloseValue: state.system.isModalViewFormCloseValue,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    isModalViewFormClose: (flag) =>
      dispatch(systemActions.isModalViewFormClose(flag)),
    getAllTemplatesByOragnization: (data) =>
      dispatch(alertsSetupActions.getAllTemplatesByOragnization(data)),
  };
};

//mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(CommunicationChannelComponent);
