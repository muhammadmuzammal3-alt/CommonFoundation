import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Container, Row, Col, Button, ButtonToolbar } from "reactstrap";
import { alertTemplatesConstants } from "../../../Constants";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { allSharedComponents, customToast } from "../../../../../shared";
import { alertTemplatesActions } from "../../../Redux/Actions";
import { AvForm, AvField } from "availity-reactstrap-validation";
import draftToHtml from "draftjs-to-html";

//You can extract any shared component needed from here.
const { Protect, TextEditor } = allSharedComponents;

const { COMPONENT_NAME } = alertTemplatesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const TemplateFormatTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [value, setValue] = useState(null);
  const [contentState, setContentState] = useState(null);
  const [isSubjectField, setIsSubjectField] = useState(false);
  const [subjectValue, setSubjectValue] = useState("");

  const onChange = (items) => {
    setValue(items);
    setContentState(null);
    setIsSubjectField(false);
  };

  const addEditorStateHandler = (event) => {
    if (isSubjectField) {
      setSubjectValue(`${subjectValue} ${event.target.value}`);
    } else {
      setContentState(event.target.value);
    }
  };

  const handleSubmit = () => {
    if (
      (props.formState.communicationChannelId === 1 && subjectValue === "") ||
      (value.blocks.length === 1 && value.blocks[0].text === "")
    ) {
      customToast(t("please_fill_required_fields"), toast.TYPE.ERROR);
      return;
    }
    const dataToSend = {
      ...props.formState,
      organizationId: props.formState.organization
        ? props.formState.organization.id
        : null,
      communicationChannelEmail:
        props.formState.communicationChannelId === 1
          ? {
              subject: subjectValue,
              body: JSON.stringify(value),
              htmlBody: draftToHtml(value),
            }
          : null,
      communicationChannelSMS:
        props.formState.communicationChannelId === 2
          ? {
              body: JSON.stringify(value),
              text: value.blocks.map((item) => item.text).join(" "),
              htmlBody: draftToHtml(value),
            }
          : null,
      communicationChannelVIBER:
        props.formState.communicationChannelId === 3
          ? {
              body: JSON.stringify(value),
              text: value.blocks.map((item) => item.text).join(" "),
              htmlBody: draftToHtml(value),
            }
          : null,
    };
    // update case
    if (props.model.id) {
      props.updateItem(props.model.id, { ...dataToSend }, props.gridState);
    } else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    if (props.formState.communicationChannelEmail) {
      setContentState(
        JSON.parse(props.formState.communicationChannelEmail.body)
      );
      setSubjectValue(props.formState.communicationChannelEmail.subject);
    } else if (props.formState.communicationChannelSMS) {
      setContentState(JSON.parse(props.formState.communicationChannelSMS.body));
    } else if (props.formState.communicationChannelVIBER) {
      setContentState(
        JSON.parse(props.formState.communicationChannelVIBER.body)
      );
    }
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
            {props.formState.communicationChannelId === 1 ? (
              <AvForm className="form" onValidSubmit={handleSubmit}>
                <div className="tab__height row m-0 tabs_scrollable">
                  <div className=" col-md-12 col-sm-12 col-12">
                    <div className="form__form-group mb-2">
                      <span className="form__form-group-label">
                        {t("alert_templates_subject")}
                      </span>
                      <span className="required-class"> *</span>
                      <div className="form__form-group-field">
                        <div className="form__form-group-input-wrap">
                          <Protect
                            itemType={SCREEN_ELEMENT_TYPES.FIELD}
                            itemName="field_alert_templates_subject"
                          >
                            <AvField
                              required
                              type="text"
                              name="subject"
                              className="input-height"
                              value={subjectValue}
                              disabled={props.model.disabled}
                              onChange={(e) => setSubjectValue(e.target.value)}
                              onClick={() => setIsSubjectField(true)}
                            />
                          </Protect>
                        </div>
                      </div>
                    </div>
                  </div>
                  <div className=" col-md-12 col-sm-12 col-12">
                    <div className="form__form-group mb-2">
                      <span className="form__form-group-label">
                        {t("alert_templates_body")}
                      </span>
                      <span className="required-class"> *</span>
                      <div className="form__form-group-field">
                        <div className="form__form-group-input-wrap">
                          <Protect
                            itemType={SCREEN_ELEMENT_TYPES.FIELD}
                            itemName="field_alert_templates_body"
                          >
                            <TextEditor
                              onChange={onChange}
                              contentState={contentState}
                              disabled={props.model.disabled}
                            />
                          </Protect>
                        </div>
                      </div>
                    </div>
                  </div>
                  <div className=" col-md-12 col-sm-12 col-12">
                    <ButtonToolbar>
                      {props.communicationChannelDynamicFields.map((item) => (
                        <Button
                          type="button"
                          color="primary"
                          size="sm"
                          className="dynamic-field"
                          value={item.value}
                          onClick={addEditorStateHandler}
                          disabled={props.model.disabled}
                        >
                          {item.label}
                        </Button>
                      ))}
                    </ButtonToolbar>
                  </div>
                </div>
              </AvForm>
            ) : props.formState.communicationChannelId === 2 ? (
              <div className="tab__height row m-0 tabs_scrollable">
                <div className=" col-md-12 col-sm-12 col-12">
                  <div className="form__form-group mb-2">
                    <span className="form__form-group-label">
                      {t("alert_templates_sms")}
                    </span>
                    <span className="required-class"> *</span>
                    <div className="form__form-group-field">
                      <div className="form__form-group-input-wrap">
                        <Protect
                          itemType={SCREEN_ELEMENT_TYPES.FIELD}
                          itemName="field_alert_templates_body"
                        >
                          <TextEditor
                            onChange={onChange}
                            contentState={contentState}
                            maxChar={160}
                            disabled={props.model.disabled}
                          />
                        </Protect>
                      </div>
                    </div>
                  </div>
                </div>
                <div className=" col-md-12 col-sm-12 col-12">
                  <ButtonToolbar>
                    {props.communicationChannelDynamicFields.map(
                      (item) =>
                        item.id !== 8 && (
                          <Button
                            type="button"
                            color="primary"
                            size="sm"
                            className="dynamic-field"
                            value={item.value}
                            onClick={addEditorStateHandler}
                            disabled={props.model.disabled}
                          >
                            {item.label}
                          </Button>
                        )
                    )}
                  </ButtonToolbar>
                </div>
              </div>
            ) : props.formState.communicationChannelId === 3 ? (
              <div className="tab__height row m-0 tabs_scrollable">
                <div className=" col-md-12 col-sm-12 col-12">
                  <div className="form__form-group mb-2">
                    <span className="form__form-group-label">
                      {t("alert_templates_viber")}
                    </span>
                    <span className="required-class"> *</span>
                    <div className="form__form-group-field">
                      <div className="form__form-group-input-wrap">
                        <Protect
                          itemType={SCREEN_ELEMENT_TYPES.FIELD}
                          itemName="field_alert_templates_body"
                        >
                          <TextEditor
                            onChange={onChange}
                            contentState={contentState}
                            maxChar={1000}
                            disabled={props.model.disabled}
                          />
                        </Protect>
                      </div>
                    </div>
                  </div>
                </div>
                <div className=" col-md-12 col-sm-12 col-12">
                  <ButtonToolbar>
                    {props.communicationChannelDynamicFields.map((item) => (
                      <Button
                        type="button"
                        color="primary"
                        size="sm"
                        className="dynamic-field"
                        value={item.value}
                        onClick={addEditorStateHandler}
                        disabled={props.model.disabled}
                      >
                        {item.label}
                      </Button>
                    ))}
                  </ButtonToolbar>
                </div>
              </div>
            ) : (
              ""
            )}
          </div>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center mr-3">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="button"
                color="success"
                className="btn btn-submit btn-success btn-sm pull-right"
                disabled={props.model.disabled}
                onClick={handleSubmit}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )}
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    spinnerActions: state.system.spinnerActions,
    formState: state.alertTemplates.formState,
    communicationChannelDynamicFields:
      state.alertTemplates.communicationChannelDynamicFields,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(alertTemplatesActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(alertTemplatesActions.updateItem(id, data, gridState)),
});

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(TemplateFormatTab);
